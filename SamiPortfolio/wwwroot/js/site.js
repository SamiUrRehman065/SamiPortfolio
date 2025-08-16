// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


document.addEventListener('DOMContentLoaded', function () {
    const menuToggle = document.querySelector('.menu-toggle');
    const navLinksContainer = document.querySelector('.navbar-links-container');
    const navLinks = document.querySelectorAll('.navbar-links a');

    // Toggle menu on button click
    menuToggle.addEventListener('click', function () {
        navLinksContainer.classList.toggle('active');
        // You can also add a class to the toggle button itself to animate the icon
        menuToggle.classList.toggle('open');
    });

    // Close the menu when a link is clicked
    navLinks.forEach(link => {
        link.addEventListener('click', function () {
            if (navLinksContainer.classList.contains('active')) {
                navLinksContainer.classList.remove('active');
                menuToggle.classList.remove('open');
            }
        });
    });
});
// Reusable function for the typing effect
function setupTypingEffect(elementSelector, textArray, typingSpeed, deletingSpeed, delayAfterTyped, delayAfterDeleted) {
    const textElement = document.querySelector(elementSelector);
    let textIndex = 0;
    let charIndex = 0;
    let isDeleting = false;

    function typeLoop() {
        const currentText = textArray[textIndex];

        // Typing logic
        if (!isDeleting && charIndex <= currentText.length) {
            textElement.textContent = currentText.substring(0, charIndex++);
        } else if (isDeleting && charIndex >= 0) {
            textElement.textContent = currentText.substring(0, charIndex--);
        }

        // State machine: check if typing or deleting is complete
        if (charIndex === currentText.length && !isDeleting) {
            isDeleting = true;
            setTimeout(typeLoop, delayAfterTyped);
            return;
        } else if (charIndex === 0 && isDeleting) {
            isDeleting = false;
            textIndex = (textIndex + 1) % textArray.length;
            setTimeout(typeLoop, delayAfterDeleted);
            return;
        }

        const baseSpeed = isDeleting ? deletingSpeed : typingSpeed;
        const randomOffset = Math.floor(Math.random() * 30);
        setTimeout(typeLoop, baseSpeed + randomOffset);
    }

    // Start the loop
    typeLoop();
}

document.addEventListener("DOMContentLoaded", () => {
    // Call the reusable function for the name
    setupTypingEffect(".typed-text", ["Sami Ur Rehman "], 200, 100, 1500, 800);

    // Call it for the tagline
    const taglineArray = [
        " Computer Scientist | Architecting Scalable Software Solutions ",
        " Full Stack .NET Developer | .NET Core , ASP.NET Core ",
    ];
    setupTypingEffect(".tagline-text", taglineArray, 160, 80, 2000, 1000);
});

document.addEventListener("DOMContentLoaded", function () {
    const track = document.querySelector('.carousel-track');
    const prevBtn = document.querySelector('.prev');
    const nextBtn = document.querySelector('.next');
    const cards = document.querySelectorAll('.project-card');

    let currentIndex = 0;

    function getCardsPerView() {
        if (window.innerWidth <= 768) return 1; // Use the same breakpoint as your CSS
        return 2; // Desktop
    }

    function updateCarousel() {
        const cardsPerView = getCardsPerView();
        const trackStyle = getComputedStyle(track);
        const gap = parseInt(trackStyle.gap) || 16; // Use a more reliable default gap value

        // Calculate the width of a single card, including half of the gap
        // (since the gap is applied between items)
        const cardWidth = cards[0].offsetWidth;
        const totalSlideWidth = cardWidth + gap;

        // Calculate the maximum index to prevent empty space
        // This is crucial for stopping at the last slide
        const maxIndex = cards.length - cardsPerView;

        if (currentIndex > maxIndex) currentIndex = maxIndex;
        if (currentIndex < 0) currentIndex = 0;

        const offset = currentIndex * totalSlideWidth;
        track.style.transform = `translateX(-${offset}px)`;
    }

    nextBtn.addEventListener('click', () => {
        const cardsPerView = getCardsPerView();

        // This is the key change: increment by cardsPerView, not 1
        currentIndex += cardsPerView;

        const maxIndex = cards.length - cardsPerView;
        if (currentIndex > maxIndex) {
            currentIndex = maxIndex;
        }

        updateCarousel();
    });

    prevBtn.addEventListener('click', () => {
        const cardsPerView = getCardsPerView();

        // This is the key change: decrement by cardsPerView
        currentIndex -= cardsPerView;

        if (currentIndex < 0) {
            currentIndex = 0;
        }

        updateCarousel();
    });

    window.addEventListener('resize', () => {
        updateCarousel();
    });

    updateCarousel(); // Initial call
});



document.addEventListener("DOMContentLoaded", function () {
    const form = document.getElementById("contactForm");
    const formMessage = document.getElementById("formMessage");
    const submitBtn = document.getElementById("submitBtn");

    form.addEventListener("submit", async function (e) {
        e.preventDefault(); // prevent full page reload
        formMessage.innerHTML = "";

        // Disable button and show spinner
        submitBtn.disabled = true;
        submitBtn.innerHTML = 'Sending... <span class="spinner"></span>';

        const formData = new FormData(form);

        try {
            const response = await fetch(form.action, {
                method: "POST",
                body: formData
            });

            const result = await response.json();

            if (result.success) {
                formMessage.innerHTML = `<div class="success-message">${result.message}</div>`;
                form.reset();
            } else {
                formMessage.innerHTML = `<div class="error-message">${result.message}</div>`;
            }

        } catch (err) {
            formMessage.innerHTML = `<div class="error-message">Something went wrong. Please try again later.</div>`;
        } finally {
            // Restore button after sending
            submitBtn.disabled = false;
            submitBtn.innerHTML = 'Send Message';

            // Auto fade message after 10 seconds
            setTimeout(() => {
                if (formMessage.firstChild) {
                    formMessage.firstChild.style.transition = 'opacity 0.5s';
                    formMessage.firstChild.style.opacity = '0';
                    setTimeout(() => formMessage.innerHTML = '', 500);
                }
            }, 10000); // 10 seconds
        }
    });
});
document.addEventListener('DOMContentLoaded', function () {
    const currentPath = window.location.pathname.toLowerCase();

    if (currentPath === '/privacy') {
        // Select all header links with hash, including logo
        const headerLinks = document.querySelectorAll('a[href^="#"]');

        headerLinks.forEach(link => {
            link.addEventListener('click', function (e) {
                e.preventDefault();
                const targetHash = link.getAttribute('href');
                // Redirect to Index with the hash
                window.location.href = '/' + targetHash;
            });
        });
    }
});
