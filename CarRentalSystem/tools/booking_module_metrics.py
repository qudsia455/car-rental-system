from __future__ import annotations

import argparse
import json
import math
from dataclasses import dataclass
from pathlib import Path
from typing import Iterable
from collections import Counter

from pygments import lex
from pygments.lexers.dotnet import CSharpLexer
from pygments.token import Token


@dataclass(frozen=True)
class LocStats:
    physical: int
    blank: int
    comment_only: int
    code: int


@dataclass(frozen=True)
class HalsteadCounts:
    n1_distinct_operators: int
    n2_distinct_operands: int
    N1_total_operators: int
    N2_total_operands: int


def _is_line_blank(line: str) -> bool:
    return line.strip() == ""


def count_loc_csharp(text: str) -> LocStats:
    """Counts physical, blank, comment-only, and code lines for C#.

    Rules:
    - A line is "code" if it contains any non-whitespace character that is not part of a comment.
    - A line is "comment-only" if, after removing whitespace, it contains only comment text.
    - Lines with both code and comment are counted as code.

    This is implemented via a lightweight state machine that tries to respect strings
    so comment markers inside strings don't get misinterpreted.
    """

    lines = text.splitlines()
    physical = len(lines)
    blank = 0
    comment_only = 0
    code = 0

    in_block_comment = False
    in_string: str | None = None  # '"', "'", or '@"' (verbatim)

    for line in lines:
        if _is_line_blank(line):
            blank += 1
            continue

        i = 0
        saw_code = False
        saw_comment = False

        while i < len(line):
            ch = line[i]
            nxt = line[i + 1] if i + 1 < len(line) else ""

            if in_block_comment:
                saw_comment = True
                if ch == "*" and nxt == "/":
                    in_block_comment = False
                    i += 2
                else:
                    i += 1
                continue

            # --- not in block comment ---
            if in_string == "@\"":
                # Verbatim string: only "" escapes a quote
                if ch == '"':
                    if nxt == '"':
                        i += 2
                        continue
                    in_string = None
                i += 1
                saw_code = True
                continue

            if in_string in ('"', "'"):
                if ch == "\\":
                    # Skip escaped character
                    i += 2
                    saw_code = True
                    continue
                if ch == in_string:
                    in_string = None
                i += 1
                saw_code = True
                continue

            # --- not in any string ---
            if ch.isspace():
                i += 1
                continue

            # Start of line comment
            if ch == "/" and nxt == "/":
                saw_comment = True
                break

            # Start of block comment
            if ch == "/" and nxt == "*":
                in_block_comment = True
                saw_comment = True
                i += 2
                continue

            # Start of verbatim string @"..."
            if ch == "@" and nxt == '"':
                in_string = "@\""
                saw_code = True
                i += 2
                continue

            # Start of normal/interpolated string
            if ch == '"':
                in_string = '"'
                saw_code = True
                i += 1
                continue

            if ch == "'":
                in_string = "'"
                saw_code = True
                i += 1
                continue

            # Any other non-whitespace character counts as code
            saw_code = True
            i += 1

        if saw_code:
            code += 1
        elif saw_comment:
            comment_only += 1
        else:
            # Non-blank line but we didn't classify; treat as code for safety.
            code += 1

    return LocStats(physical=physical, blank=blank, comment_only=comment_only, code=code)


def count_loc_generic(text: str) -> tuple[int, int, int]:
    """For non-C# (e.g., Razor), count physical, blank, and non-blank lines."""
    lines = text.splitlines()
    physical = len(lines)
    blank = sum(1 for l in lines if _is_line_blank(l))
    non_blank = physical - blank
    return physical, blank, non_blank


def halstead_counts_csharp(text: str) -> HalsteadCounts:
    """Compute Halstead basic counts for C# using Pygments tokenization.

    Classification (transparent + consistent):
    - Operators: Keywords, Operators, Punctuation
    - Operands: Names (identifiers) + literals (strings, numbers)

    Notes:
    - Comments/whitespace are ignored.
    - This is token-based; the exact numbers can vary vs other tools depending
      on operator/operand classification.
    """

    operators: list[str] = []
    operands: list[str] = []

    for tok_type, tok_val in lex(text, CSharpLexer()):
        if tok_type in Token.Text or tok_type in Token.Text.Whitespace:
            continue
        if tok_type in Token.Comment:
            continue

        # Operators
        if tok_type in Token.Keyword or tok_type in Token.Operator or tok_type in Token.Punctuation:
            val = tok_val.strip()
            if val:
                operators.append(val)
            continue

        # Operands
        if tok_type in Token.Name or tok_type in Token.Literal.String or tok_type in Token.Literal.Number:
            val = tok_val.strip()
            if val:
                operands.append(val)
            continue

        # Ignore all other token categories.

    distinct_ops = set(operators)
    distinct_operands = set(operands)

    return HalsteadCounts(
        n1_distinct_operators=len(distinct_ops),
        n2_distinct_operands=len(distinct_operands),
        N1_total_operators=len(operators),
        N2_total_operands=len(operands),
    )


def halstead_metrics(counts: HalsteadCounts) -> dict[str, float]:
    n1 = counts.n1_distinct_operators
    n2 = counts.n2_distinct_operands
    N1 = counts.N1_total_operators
    N2 = counts.N2_total_operands

    vocab = n1 + n2
    length = N1 + N2

    volume = 0.0
    if vocab > 0 and length > 0:
        volume = float(length) * math.log2(float(vocab))

    difficulty = 0.0
    if n2 > 0:
        difficulty = (n1 / 2.0) * (N2 / n2)

    effort = difficulty * volume
    time_seconds = effort / 18.0 if effort > 0 else 0.0
    bugs = volume / 3000.0 if volume > 0 else 0.0

    return {
        "vocabulary": float(vocab),
        "length": float(length),
        "volume": volume,
        "difficulty": difficulty,
        "effort": effort,
        "time_seconds": time_seconds,
        "bugs": bugs,
    }


def read_text(path: Path) -> str:
    return path.read_text(encoding="utf-8", errors="replace")


def booking_module_files(
    car_rental_system_dir: Path,
    *,
    scope: str,
    include_db_context: bool,
) -> dict[str, list[Path]]:
    """Return a curated set of paths that implement the booking module.

    Scopes:
    - booking-return: only booking+return logic (smallest "single module" scope)
    - core: booking/return + car selection UI
    - extended: includes user rental history + admin rental records (may include non-booking code)
    """

    scope = scope.strip().lower()
    if scope not in {"booking-return", "core", "extended"}:
        raise SystemExit("--scope must be one of: booking-return, core, extended")

    if scope == "booking-return":
        cs = [
            car_rental_system_dir / "Controllers" / "HomeController.cs",
            car_rental_system_dir / "Models" / "Rental.cs",
        ]

        cshtml: list[Path] = []
    elif scope == "core":
        cs = [
            car_rental_system_dir / "Controllers" / "HomeController.cs",
            car_rental_system_dir / "Controllers" / "CarsController.cs",
            car_rental_system_dir / "Models" / "Rental.cs",
            car_rental_system_dir / "Models" / "Car.cs",
        ]

        cshtml = [
            car_rental_system_dir / "Views" / "Home" / "Index.cshtml",
            car_rental_system_dir / "Views" / "Cars" / "_CarsPartial.cshtml",
        ]
    else:
        cs = [
            car_rental_system_dir / "Controllers" / "HomeController.cs",
            car_rental_system_dir / "Controllers" / "CarsController.cs",
            car_rental_system_dir / "Controllers" / "UserPanelController.cs",
            car_rental_system_dir / "Controllers" / "AdminController.cs",
            car_rental_system_dir / "Models" / "Rental.cs",
            car_rental_system_dir / "Models" / "Car.cs",
            car_rental_system_dir / "Models" / "Users.cs",
            car_rental_system_dir / "ViewModels" / "UserPanelViewModel.cs",
        ]

        cshtml = [
            car_rental_system_dir / "Views" / "Home" / "Index.cshtml",
            car_rental_system_dir / "Views" / "Cars" / "_CarsPartial.cshtml",
            car_rental_system_dir / "Views" / "UserPanel" / "Index.cshtml",
            car_rental_system_dir / "Views" / "Admin" / "Dashboard.cshtml",
        ]

    if include_db_context:
        cs.append(car_rental_system_dir / "Data" / "AppDbContext.cs")

    return {"cs": cs, "cshtml": cshtml}


def ensure_all_exist(paths: Iterable[Path]) -> None:
    missing = [p for p in paths if not p.exists()]
    if missing:
        msg = "\n".join(str(p) for p in missing)
        raise SystemExit(f"Missing expected file(s):\n{msg}")


def main() -> int:
    parser = argparse.ArgumentParser(description="Compute LOC + Halstead for the car booking module")
    parser.add_argument(
        "--scope",
        default="booking-return",
        choices=["booking-return", "core", "extended"],
        help="Module scope preset. 'booking-return' is the smallest single-module scope.",
    )
    parser.add_argument(
        "--include-db-context",
        action="store_true",
        help="Include Data/AppDbContext.cs (contains large seed data; increases LOC)",
    )
    parser.add_argument(
        "--out",
        default=None,
        help="Optional output JSON path. Defaults to CarRentalSystem/tools/booking_module_metrics.json",
    )
    args = parser.parse_args()

    tools_dir = Path(__file__).resolve().parent
    car_rental_system_dir = tools_dir.parent

    files = booking_module_files(
        car_rental_system_dir,
        scope=str(args.scope),
        include_db_context=bool(args.include_db_context),
    )
    ensure_all_exist([*files["cs"], *files["cshtml"]])

    per_file: dict[str, dict] = {}

    totals_cs_loc = LocStats(physical=0, blank=0, comment_only=0, code=0)
    totals_cshtml_loc = {"physical": 0, "blank": 0, "non_blank": 0}

    # Halstead totals across all C# files
    all_ops_distinct: set[str] = set()
    all_operands_distinct: set[str] = set()
    total_ops = 0
    total_operands = 0
    ops_counter: Counter[str] = Counter()
    operands_counter: Counter[str] = Counter()

    # We also store per-file Halstead counts for traceability.
    for p in files["cs"]:
        txt = read_text(p)
        loc = count_loc_csharp(txt)

        # Aggregate LOC
        totals_cs_loc = LocStats(
            physical=totals_cs_loc.physical + loc.physical,
            blank=totals_cs_loc.blank + loc.blank,
            comment_only=totals_cs_loc.comment_only + loc.comment_only,
            code=totals_cs_loc.code + loc.code,
        )

        # Halstead per file
        counts = halstead_counts_csharp(txt)

        # Re-tokenize once to also gather distinct operator/operand sets (module totals)
        operators: list[str] = []
        operands: list[str] = []
        for tok_type, tok_val in lex(txt, CSharpLexer()):
            if tok_type in Token.Text or tok_type in Token.Text.Whitespace or tok_type in Token.Comment:
                continue
            if tok_type in Token.Keyword or tok_type in Token.Operator or tok_type in Token.Punctuation:
                val = tok_val.strip()
                if val:
                    operators.append(val)
            elif tok_type in Token.Name or tok_type in Token.Literal.String or tok_type in Token.Literal.Number:
                val = tok_val.strip()
                if val:
                    operands.append(val)

        all_ops_distinct.update(operators)
        all_operands_distinct.update(operands)
        total_ops += len(operators)
        total_operands += len(operands)
        ops_counter.update(operators)
        operands_counter.update(operands)

        per_file[str(p.relative_to(car_rental_system_dir)).replace("\\", "/")] = {
            "type": "cs",
            "loc": loc.__dict__,
            "halstead_counts": counts.__dict__,
            "halstead_metrics": halstead_metrics(counts),
        }

    for p in files["cshtml"]:
        txt = read_text(p)
        physical, blank, non_blank = count_loc_generic(txt)
        totals_cshtml_loc["physical"] += physical
        totals_cshtml_loc["blank"] += blank
        totals_cshtml_loc["non_blank"] += non_blank

        per_file[str(p.relative_to(car_rental_system_dir)).replace("\\", "/")] = {
            "type": "cshtml",
            "loc": {"physical": physical, "blank": blank, "non_blank": non_blank},
        }

    module_halstead_counts = HalsteadCounts(
        n1_distinct_operators=len(all_ops_distinct),
        n2_distinct_operands=len(all_operands_distinct),
        N1_total_operators=total_ops,
        N2_total_operands=total_operands,
    )

    operators_table = [
        {"token": tok, "count": int(cnt)}
        for tok, cnt in sorted(ops_counter.items(), key=lambda kv: (-kv[1], kv[0]))
    ]
    operands_table = [
        {"token": tok, "count": int(cnt)}
        for tok, cnt in sorted(operands_counter.items(), key=lambda kv: (-kv[1], kv[0]))
    ]

    out = {
        "module": "Car Booking Module",
        "scope": str(args.scope),
        "include_db_context": bool(args.include_db_context),
        "files": {
            "cs": [str(p.relative_to(car_rental_system_dir)).replace("\\", "/") for p in files["cs"]],
            "cshtml": [str(p.relative_to(car_rental_system_dir)).replace("\\", "/") for p in files["cshtml"]],
        },
        "totals": {
            "loc": {
                "csharp": totals_cs_loc.__dict__,
                "cshtml": totals_cshtml_loc,
                "all_physical": totals_cs_loc.physical + totals_cshtml_loc["physical"],
                "all_blank": totals_cs_loc.blank + totals_cshtml_loc["blank"],
                "all_non_blank": (totals_cs_loc.physical - totals_cs_loc.blank)
                + totals_cshtml_loc["non_blank"],
            },
            "halstead": {
                "counts": module_halstead_counts.__dict__,
                "metrics": halstead_metrics(module_halstead_counts),
                "operator_occurrences": operators_table,
                "operand_occurrences": operands_table,
            },
        },
        "per_file": per_file,
        "notes": {
            "loc": "C# LOC includes code/comment separation; Razor LOC is physical+blank+non-blank only.",
            "halstead": "Operators=keywords/operators/punctuation; Operands=identifiers+string/number literals; comments ignored.",
        },
    }

    default_name = f"booking_module_metrics.{str(args.scope)}.json"
    out_path = Path(args.out) if args.out else (tools_dir / default_name)
    out_path.write_text(json.dumps(out, indent=2), encoding="utf-8")

    print(f"Wrote: {out_path}")
    print("--- LOC totals ---")
    print(out["totals"]["loc"])
    print("--- Halstead totals ---")
    print(out["totals"]["halstead"])

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
