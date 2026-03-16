
const search = document.querySelector("#searchInput");
const categoryButtons = document.getElementsByClassName("category-btn");
const sortButtons = document.getElementsByClassName("sort");

document.addEventListener("DOMContentLoaded", () => {
    search.addEventListener("input", updateContactCards);

    for (let button of categoryButtons)
        button.addEventListener("click", () => handleButtonSelection(button, categoryButtons));

    for (let button of sortButtons)
        button.addEventListener("click", () => handleButtonSelection(button, sortButtons));
});

function handleButtonSelection(clickedButton, buttonList) {
    for (let button of buttonList)
        button.classList.remove("selected");

    clickedButton.classList.add("selected");

    updateContactCards({ target: { value: search.value } });
}


async function updateContactCards(event) {
    if (!event.target.value.match(/^[A-Za-z]+$/)) // ignores non alpha characters
        search.value = search.value.replace(/[^a-zA-Z]/g, '');

    const selectedCategory = Array.from(categoryButtons).find(btn => btn.classList.contains("selected"))?.value || '';
    const selectedSort = Array.from(sortButtons).find(btn => btn.classList.contains("selected"))?.value || '';

    const response = await fetch(
        `/News/FilterNews?searchTerm=${search.value}` +
        `&category=${selectedCategory}&sort=${selectedSort}`
    );

    const html = await response.text();

    document.getElementById("newsContainer").outerHTML = html;
}
