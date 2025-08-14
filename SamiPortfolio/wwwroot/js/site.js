// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
const typedText = document.querySelector(".typed-text");
const cursor = document.querySelector(".cursor");
const textArray = ["Sami Ur Rehman "];
let textIndex = 0;
let charIndex = 0;
let isDeleting = false;

function typeLoop() {
    const currentText = textArray[textIndex];

    if (!typedText.classList.contains("visible")) {
        typedText.classList.add("visible");
    }

    if (!isDeleting && charIndex <= currentText.length) {
        typedText.textContent = currentText.substring(0, charIndex++);
    } else if (isDeleting && charIndex >= 0) {
        typedText.textContent = currentText.substring(0, charIndex--);
    }

    if (charIndex === currentText.length && !isDeleting) {
        isDeleting = true;
        setTimeout(typeLoop, 1500);
        return;
    } else if (charIndex === 0 && isDeleting) {
        typedText.classList.remove("visible");
        isDeleting = false;
        setTimeout(typeLoop, 800);
        return;
    }

    const baseSpeed = isDeleting ? 100 : 200;
    const randomOffset = Math.floor(Math.random() * 40);
    setTimeout(typeLoop, baseSpeed + randomOffset);
}

document.addEventListener("DOMContentLoaded", () => {
    setTimeout(typeLoop, 500);
});


const taglineText = document.querySelector(".tagline-text");
const taglineCursor = document.querySelector(".tagline-cursor");
const taglineArray = [
    "Computer Scientist | Architecting Scalable Software Solutions ",
    "Full Stack .NET Developer | .NET Core , ASP.NET Core ",
    
];

let taglineIndex = 0;
let taglineCharIndex = 0;
let taglineDeleting = false;

function taglineLoop() {
    const currentTagline = taglineArray[taglineIndex];

    if (!taglineText.classList.contains("visible")) {
        taglineText.classList.add("visible");
    }

    if (!taglineDeleting && taglineCharIndex <= currentTagline.length) {
        taglineText.textContent = currentTagline.substring(0, taglineCharIndex++);
    } else if (taglineDeleting && taglineCharIndex >= 0) {
        taglineText.textContent = currentTagline.substring(0, taglineCharIndex--);
    }

    if (taglineCharIndex === currentTagline.length && !taglineDeleting) {
        taglineDeleting = true;
        setTimeout(taglineLoop, 2000);
        return;
    } else if (taglineCharIndex === 0 && taglineDeleting) {
        taglineDeleting = false;
        taglineIndex = (taglineIndex + 1) % taglineArray.length;
        taglineText.classList.remove("visible");
        setTimeout(taglineLoop, 1000);
        return;
    }

    const baseSpeed = taglineDeleting ? 80 : 160;
    const randomOffset = Math.floor(Math.random() * 30);
    setTimeout(taglineLoop, baseSpeed + randomOffset);
}

document.addEventListener("DOMContentLoaded", () => {
    setTimeout(taglineLoop, 1000);
});
