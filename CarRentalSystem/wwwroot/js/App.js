 // Logo URLs
     const logos = {
  porsche: "https://1000logos.net/wp-content/uploads/2018/02/Porsche-Logo.png",
 toyota: "/images/tota-logo.png",
  bmw: "https://upload.wikimedia.org/wikipedia/commons/thumb/4/44/BMW.svg/200px-BMW.svg.png",
  ford: "https://1000logos.net/wp-content/uploads/2018/02/Ford-Logo.png",
  mercedes: "https://upload.wikimedia.org/wikipedia/commons/thumb/9/90/Mercedes-Logo.svg/512px-Mercedes-Logo.svg.png"
};


// Crousal of hero section
const myCarousel = document.querySelector('#carouselExample');
const carousel = new bootstrap.Carousel(myCarousel, {
    interval: 3000,
    ride: 'carousel',
    pause: false,
    wrap: true
});

// Animation control of logo display
let isFirstClick = true;
let selectedBrand = null;
function showLogo(brand) {
    const logoDisplay = document.getElementById('logo-display');
    const confirmBtn = document.getElementById('confirm-btn');

    logoDisplay.innerHTML = `<img src="${logos[brand]}" alt="${brand} logo" />`;

    logoDisplay.style.animation = 'none';
    logoDisplay.offsetHeight;
    logoDisplay.style.animation = isFirstClick ? 'slideUpFadeIn 0.2s ease-out forwards' : 'slideLeftFade 0.2s ease-out forwards';
    isFirstClick = false;

    confirmBtn.classList.remove('d-none');
    selectedBrand = brand;
}

// Fade-in for sections
const faders = document.querySelectorAll('.fade-in');
const observer = new IntersectionObserver(entries => {
    entries.forEach(entry => {
        if (entry.isIntersecting) {
            entry.target.classList.add('visible');
            observer.unobserve(entry.target);
        }
    });
}, { threshold: 0.2 });
faders.forEach(fader => observer.observe(fader));

// Confirm button click section
document.getElementById("confirm-btn").addEventListener("click", function () {
    if (!selectedBrand) return;

    const sections = ["porsche", "toyota", "bmw", "ford", "mercedes"];
    sections.forEach(brand => {
        const sec = document.getElementById(brand + '-cards-section');
        if (sec) sec.style.display = "none";
    });

    const section = document.getElementById(selectedBrand + '-cards-section');
    section.style.display = "block";

    fetch(`/Cars/GetByBrand?brand=${selectedBrand}`)
        .then(res => res.text())
        .then(html => {
          
            const tempDiv = document.createElement('div');
            tempDiv.innerHTML = html;
            const cardsDiv = tempDiv.querySelector(`#${selectedBrand}-all-cards`);
            buildCarousel(cardsDiv, selectedBrand + '-carousel-inner');
        });

    // Fade in section
    section.style.opacity = 0;
    setTimeout(() => {
        section.style.transition = "opacity 0.6s ease";
        section.style.opacity = 1;
        section.scrollIntoView({ behavior: "smooth" });
    }, 300);
});


// Carousel builder important
function buildCarousel(cardsWrapper, carouselId) {
    const carouselInner = document.getElementById(carouselId);
    carouselInner.innerHTML = "";

    const cards = cardsWrapper.querySelectorAll('.col-md-4');
    let page = [];

    cards.forEach((card, index) => {
        page.push(card.outerHTML);

        if ((index + 1) % 6 === 0 || index === cards.length - 1) {
            const item = document.createElement('div');
            item.classList.add('carousel-item');
            if (carouselInner.children.length === 0) item.classList.add('active');

            item.innerHTML = `<div class="container"><div class="row g-4 justify-content-center">${page.join('')}</div></div>`;
            carouselInner.appendChild(item);
            page = [];
        }
    });
}


document.addEventListener("DOMContentLoaded", () => {
    const bookingModal = document.getElementById("bookingModal");
    const returnModal = document.getElementById("returnModal");
    const bookingCloseBtn = bookingModal.querySelector(".close-btn");
    const returnCloseBtn = returnModal.querySelector(".close-btn");
    const daysInput = bookingModal.querySelector("#rental-days");
    const costInput = bookingModal.querySelector("#rental-cost");
    let selectedCarPrice = 0;


    document.body.addEventListener("click", (e) => {
        // BOOK NOW
        if (e.target.classList.contains("btn-book")) {
            e.preventDefault();
            const card = e.target.closest(".car-card");
            const carImg = card.querySelector("img").src;
            const carName = card.querySelector(".card-title").textContent;
            const carPrice = card.dataset.price || 100;

            selectedCarPrice = parseInt(carPrice);

            bookingModal.querySelector("#modal-car-img").src = carImg;
            bookingModal.querySelector("h2#modal-car-name").textContent = carName;
            bookingModal.querySelector("#hidden-car-name").value = carName;

            daysInput.value = "";
            costInput.value = "";

            bookingModal.style.display = "flex";
            document.body.classList.add("modal-open");
        }
        // RETURN CAR
        if (e.target.classList.contains("btn-return")) {
            e.preventDefault();
            const card = e.target.closest(".car-card");
            const carImg = card.querySelector("img").src;
            const carName = card.querySelector(".card-title").textContent;

            returnModal.querySelector("#modal-car-img").src = carImg;
            returnModal.querySelector("#modal-car-name").textContent = carName;

            returnModal.style.display = "flex";
            document.body.classList.add("modal-open");
        }
    });
    // Close modals
    bookingCloseBtn.addEventListener("click", () => {
        bookingModal.style.display = "none";
        document.body.classList.remove("modal-open");
    });
    returnCloseBtn.addEventListener("click", () => {
        returnModal.style.display = "none";
        document.body.classList.remove("modal-open");
    });
    // Dynamic cost calculation
    daysInput.addEventListener("input", () => {
        const days = parseInt(daysInput.value) || 0;
        costInput.value = days > 0 ? (days * selectedCarPrice) : "";
    });
    // Booking form validation
    const form = document.getElementById('bookingForm');
    const errorBox = document.getElementById('errors');

    form.addEventListener('submit', function (e) {
        e.preventDefault();
        errorBox.style.display = "none";

        const phone = document.getElementById('phone').value.trim();
        const days = document.getElementById('rental-days').value.trim();

        if (!/^\d{11}$/.test(phone)) {
            errorBox.textContent = "Phone number must be exactly 11 digits.";
            errorBox.style.display = "block";
            return;
        }
        if (!/^\d+$/.test(days) || parseInt(days) < 1) {
            errorBox.textContent = "Number of days must be a valid number (min 1).";
            errorBox.style.display = "block";
            return;
        }
        errorBox.style.display = "none";
        form.submit();
    });
    // Return form validation
    const returnForm = document.getElementById("returnForm");

    returnForm.addEventListener("submit", function (e) {
        e.preventDefault();

        const rentalId = document.getElementById("rental-id").value.trim();
        const phoneNum = document.getElementById("phone-number").value.trim();

        if (!/^[A-Z]{3}-\d{5}$/.test(rentalId)) {
            alert("Rental ID must be in format ABC-12345.");
            return;
        }

        if (!/^\d{11}$/.test(phoneNum)) {
            alert("Phone number must be exactly 11 digits.");
            return;
        }
        returnForm.submit();
    });
});


