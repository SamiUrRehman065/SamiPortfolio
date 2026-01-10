// ============================================
// SAMI UR REHMAN - PORTFOLIO JAVASCRIPT
// Enhanced interactions and animations
// ============================================

'use strict';

// ============================================
// MOBILE NAVIGATION
// ============================================
document.addEventListener('DOMContentLoaded', function () {
    const menuToggle = document.querySelector('.menu-toggle');
    const navLinksContainer = document.querySelector('.navbar-links-container');
    const navLinks = document.querySelectorAll('.navbar-links a');

    if (menuToggle && navLinksContainer) {
        menuToggle.addEventListener('click', function () {
            const isOpen = navLinksContainer.classList.toggle('active');
            menuToggle.classList.toggle('open');
            menuToggle.setAttribute('aria-expanded', isOpen);
            document.body.style.overflow = isOpen ? 'hidden' : '';
        });

        navLinks.forEach(link => {
            link.addEventListener('click', function () {
                navLinksContainer.classList.remove('active');
                menuToggle.classList.remove('open');
                menuToggle.setAttribute('aria-expanded', 'false');
                document.body.style.overflow = '';
            });
        });

        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape' && navLinksContainer.classList.contains('active')) {
                navLinksContainer.classList.remove('active');
                menuToggle.classList.remove('open');
                menuToggle.setAttribute('aria-expanded', 'false');
                document.body.style.overflow = '';
            }
        });
    }
});

// ============================================
// TYPING EFFECT - SHORTENED TAGLINES
// ============================================
function setupTypingEffect(elementSelector, textArray, typingSpeed, deletingSpeed, delayAfterTyped, delayAfterDeleted) {
    const textElement = document.querySelector(elementSelector);
    if (!textElement) return;

    let textIndex = 0;
    let charIndex = 0;
    let isDeleting = false;

    function typeLoop() {
        const currentText = textArray[textIndex];

        if (!isDeleting && charIndex <= currentText.length) {
            textElement.textContent = currentText.substring(0, charIndex++);
        } else if (isDeleting && charIndex >= 0) {
            textElement.textContent = currentText.substring(0, charIndex--);
        }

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

    typeLoop();
}

document.addEventListener("DOMContentLoaded", () => {
    // Name typing effect
    setupTypingEffect(".typed-text", ["Sami Ur Rehman "], 150, 80, 2000, 500);

    // Tagline typing effect - SHORTENED to fit all screens
    const taglineArray = [
        "Full Stack .NET Developer ",
        "ASP.NET Core Specialist ",
        "Building Scalable Solutions ",
        "Clean Code Enthusiast "
    ];
    setupTypingEffect(".tagline-text", taglineArray, 80, 40, 2000, 600);
});

// ============================================
// PROJECT CAROUSEL
// ============================================
document.addEventListener("DOMContentLoaded", function () {
    const track = document.querySelector('.carousel-track');
    const prevBtn = document.querySelector('.prev');
    const nextBtn = document.querySelector('.next');
    // Support both old and new card class
    const cards = document.querySelectorAll('.project-card');

    if (!track || !prevBtn || !nextBtn || cards.length === 0) return;

    let currentIndex = 0;
    let isAnimating = false;

    function getCardsPerView() {
        if (window.innerWidth <= 768) return 1;
        if (window.innerWidth <= 1024) return 2;
        return 2;
    }

    function updateCarousel(smooth = true) {
        const cardsPerView = getCardsPerView();
        const gap = parseInt(getComputedStyle(track).gap) || 24;
        const cardWidth = cards[0].offsetWidth;
        const totalSlideWidth = cardWidth + gap;
        const maxIndex = Math.max(0, cards.length - cardsPerView);

        currentIndex = Math.min(Math.max(0, currentIndex), maxIndex);

        const offset = currentIndex * totalSlideWidth;
        track.style.transition = smooth ? 'transform 0.5s cubic-bezier(0.4, 0, 0.2, 1)' : 'none';
        track.style.transform = `translateX(-${offset}px)`;

        prevBtn.disabled = currentIndex === 0;
        nextBtn.disabled = currentIndex >= maxIndex;
        prevBtn.style.opacity = currentIndex === 0 ? '0.5' : '1';
        nextBtn.style.opacity = currentIndex >= maxIndex ? '0.5' : '1';
    }

    function navigate(direction) {
        if (isAnimating) return;
        isAnimating = true;

        const cardsPerView = getCardsPerView();
        const maxIndex = Math.max(0, cards.length - cardsPerView);

        if (direction === 'next') {
            currentIndex = Math.min(currentIndex + 1, maxIndex);
        } else {
            currentIndex = Math.max(currentIndex - 1, 0);
        }

        updateCarousel();
        setTimeout(() => isAnimating = false, 500);
    }

    nextBtn.addEventListener('click', () => navigate('next'));
    prevBtn.addEventListener('click', () => navigate('prev'));

    // Keyboard navigation
    document.addEventListener('keydown', function (e) {
        const carousel = document.querySelector('.carousel-wrapper');
        if (!carousel) return;

        const rect = carousel.getBoundingClientRect();
        const isInView = rect.top < window.innerHeight && rect.bottom > 0;

        if (isInView) {
            if (e.key === 'ArrowRight') navigate('next');
            if (e.key === 'ArrowLeft') navigate('prev');
        }
    });

    // Touch/Swipe support
    let touchStartX = 0;
    let touchEndX = 0;

    track.addEventListener('touchstart', (e) => {
        touchStartX = e.changedTouches[0].screenX;
    }, { passive: true });

    track.addEventListener('touchend', (e) => {
        touchEndX = e.changedTouches[0].screenX;
        const diff = touchStartX - touchEndX;

        if (Math.abs(diff) > 50) {
            if (diff > 0) navigate('next');
            else navigate('prev');
        }
    }, { passive: true });

    // Resize handler with debounce
    let resizeTimeout;
    window.addEventListener('resize', () => {
        clearTimeout(resizeTimeout);
        resizeTimeout = setTimeout(() => updateCarousel(false), 150);
    });

    updateCarousel(false);
});

// ============================================
// CONTACT FORM
// ============================================
document.addEventListener("DOMContentLoaded", function () {
    const form = document.getElementById("contactForm");
    const formMessage = document.getElementById("formMessage");
    const submitBtn = document.getElementById("submitBtn");

    if (!form || !formMessage || !submitBtn) return;

    form.addEventListener("submit", async function (e) {
        e.preventDefault();
        formMessage.innerHTML = "";

        // Disable button and show loading state
        submitBtn.disabled = true;
        const originalContent = submitBtn.innerHTML;
        submitBtn.innerHTML = '<span>Sending...</span><span class="spinner"></span>';

        const formData = new FormData(form);

        try {
            const response = await fetch(form.action, {
                method: "POST",
                body: formData
            });

            const result = await response.json();

            if (result.success) {
                formMessage.innerHTML = `
                    <div class="success-message">
                        <i class="fas fa-check-circle"></i>
                        <span>${result.message}</span>
                    </div>`;
                form.reset();
            } else {
                formMessage.innerHTML = `
                    <div class="error-message">
                        <i class="fas fa-exclamation-circle"></i>
                        <span>${result.message}</span>
                    </div>`;
            }

        } catch (err) {
            formMessage.innerHTML = `
                <div class="error-message">
                    <i class="fas fa-exclamation-circle"></i>
                    <span>Something went wrong. Please try again later.</span>
                </div>`;
        } finally {
            submitBtn.disabled = false;
            submitBtn.innerHTML = originalContent;

            // Auto-hide message after 8 seconds
            setTimeout(() => {
                const message = formMessage.firstChild;
                if (message) {
                    message.style.transition = 'opacity 0.5s ease, transform 0.5s ease';
                    message.style.opacity = '0';
                    message.style.transform = 'translateY(-10px)';
                    setTimeout(() => formMessage.innerHTML = '', 500);
                }
            }, 8000);
        }
    });
});

// ============================================
// SCROLL REVEAL ANIMATION
// ============================================
document.addEventListener("DOMContentLoaded", function () {
    const revealElements = document.querySelectorAll('.reveal, .reveal-left, .reveal-right, .reveal-scale');

    if (revealElements.length === 0) return;

    const revealOnScroll = () => {
        const windowHeight = window.innerHeight;
        const revealPoint = 100;

        revealElements.forEach(element => {
            const elementTop = element.getBoundingClientRect().top;

            if (elementTop < windowHeight - revealPoint) {
                element.classList.add('active');
            }
        });
    };

    // Initial check
    revealOnScroll();

    // Throttled scroll listener
    let ticking = false;
    window.addEventListener('scroll', () => {
        if (!ticking) {
            requestAnimationFrame(() => {
                revealOnScroll();
                ticking = false;
            });
            ticking = true;
        }
    }, { passive: true });
});

// ============================================
// SMOOTH SCROLL FOR ANCHOR LINKS
// ============================================
document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            const targetId = this.getAttribute('href');
            if (targetId === '#') return;

            const target = document.querySelector(targetId);
            if (target) {
                e.preventDefault();
                target.scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            }
        });
    });
});

// ============================================
// PRIVACY PAGE NAVIGATION
// ============================================
document.addEventListener('DOMContentLoaded', function () {
    const currentPath = window.location.pathname.toLowerCase();

    if (currentPath === '/privacy') {
        const headerLinks = document.querySelectorAll('a[href^="#"]');

        headerLinks.forEach(link => {
            link.addEventListener('click', function (e) {
                e.preventDefault();
                const targetHash = link.getAttribute('href');
                window.location.href = '/' + targetHash;
            });
        });
    }
});

// ============================================
// HEADER SCROLL EFFECT
// ============================================
document.addEventListener('DOMContentLoaded', function () {
    const header = document.querySelector('.sticky-header');
    if (!header) return;

    let lastScrollY = 0;
    let ticking = false;

    const updateHeader = () => {
        const scrollY = window.scrollY;

        if (scrollY > 100) {
            header.classList.add('scrolled');
        } else {
            header.classList.remove('scrolled');
        }

        // Hide on scroll down, show on scroll up
        if (scrollY > lastScrollY && scrollY > 200) {
            header.style.transform = 'translateY(-100%)';
        } else {
            header.style.transform = 'translateY(0)';
        }

        lastScrollY = scrollY;
        ticking = false;
    };

    window.addEventListener('scroll', () => {
        if (!ticking) {
            requestAnimationFrame(updateHeader);
            ticking = true;
        }
    }, { passive: true });
});

// ============================================
// BACK TO TOP VISIBILITY
// ============================================
document.addEventListener('DOMContentLoaded', function () {
    const backToTop = document.querySelector('.back-to-top');
    if (!backToTop) return;

    const toggleVisibility = () => {
        if (window.scrollY > 500) {
            backToTop.classList.add('visible');
        } else {
            backToTop.classList.remove('visible');
        }
    };

    window.addEventListener('scroll', toggleVisibility, { passive: true });
    toggleVisibility();
});

// ============================================
// PRELOADER (Optional)
// ============================================
window.addEventListener('load', function () {
    const loader = document.querySelector('.page-loading');
    if (loader) {
        loader.classList.add('loaded');
        setTimeout(() => loader.remove(), 500);
    }
});

// ============================================
// INTERSECTION OBSERVER FOR SECTIONS
// ============================================
document.addEventListener('DOMContentLoaded', function () {
    const sections = document.querySelectorAll('section[id]');
    const navLinks = document.querySelectorAll('.navbar-links a');

    if (sections.length === 0 || navLinks.length === 0) return;

    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const id = entry.target.getAttribute('id');
                navLinks.forEach(link => {
                    link.classList.remove('active');
                    if (link.getAttribute('href') === `#${id}`) {
                        link.classList.add('active');
                    }
                });
            }
        });
    }, {
        rootMargin: '-50% 0px -50% 0px'
    });

    sections.forEach(section => observer.observe(section));
});

// ============================================
// LAZY LOAD IMAGES
// ============================================
document.addEventListener('DOMContentLoaded', function () {
    const lazyImages = document.querySelectorAll('img[loading="lazy"]');

    if ('IntersectionObserver' in window) {
        const imageObserver = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    const img = entry.target;
                    img.classList.add('loaded');
                    imageObserver.unobserve(img);
                }
            });
        });

        lazyImages.forEach(img => imageObserver.observe(img));
    }
});

// ============================================
// FOOTER QUOTES CAROUSEL
// ============================================
document.addEventListener('DOMContentLoaded', function () {
    const quotes = document.querySelectorAll('.footer-quote');
    const dots = document.querySelectorAll('.quote-dot');

    if (quotes.length === 0 || dots.length === 0) return;

    let currentIndex = 0;
    let intervalId;

    function showQuote(index) {
        quotes.forEach((quote, i) => {
            quote.classList.toggle('active', i === index);
        });
        dots.forEach((dot, i) => {
            dot.classList.toggle('active', i === index);
        });
        currentIndex = index;
    }

    function nextQuote() {
        const next = (currentIndex + 1) % quotes.length;
        showQuote(next);
    }

    function startAutoPlay() {
        intervalId = setInterval(nextQuote, 2000);
    }

    function stopAutoPlay() {
        clearInterval(intervalId);
    }

    // Click on dots to change quote
    dots.forEach((dot, index) => {
        dot.addEventListener('click', () => {
            stopAutoPlay();
            showQuote(index);
            startAutoPlay();
        });
    });

    // Start auto-rotation
    startAutoPlay();

    // Pause on hover
    const carousel = document.querySelector('.footer-quotes-carousel');
    if (carousel) {
        carousel.addEventListener('mouseenter', stopAutoPlay);
        carousel.addEventListener('mouseleave', startAutoPlay);
    }
});