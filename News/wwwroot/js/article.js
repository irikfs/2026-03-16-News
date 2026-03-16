
//const addCommentForm = document.getElementById("addCommentForm");
//const addCommentButton = document.getElementById("addCommentButton");
//const firstnameInput = document.getElementById("firstname");
//const lastnameInput = document.getElementById("lastname");
//const contentInput = document.getElementById("content");
//const idInput = document.getElementById("id");
//const commentsContainer = document.getElementById("commentsContainer");

//document.addEventListener("DOMContentLoaded", () => {
//    addCommentButton.addEventListener("click", updateComments);
//    addCommentForm.addEventListener("submit", () => {
//        event.preventDefault();
//    });
//});

//async function updateComments() {
//    const params = new URLSearchParams({
//        id: idInput.value,
//        firstname: firstnameInput.value,
//        lastname: lastnameInput.value,
//        content: contentInput.value
//    });

//    try {
//        const response = await fetch(`/News/AddComment?${params.toString()}`);

//        if (response.ok) {
//            const html = await response.text();
//            commentsContainer.innerHTML = html;

//            firstnameInput.value = "";
//            lastnameInput.value = "";
//            contentInput.value = "";
//        } else if (response.status == 400) {
//            const errors = await response.json();
//            displayErrors(errors);
//        } else {
//            console.error("Failed to update comments:", response.statusText);
//        }
//    } catch (error) {
//        console.error("Error during fetch:", error);
//    }
//}


//function displayErrors(errors) {
//    // clear previous errors
//    document.querySelectorAll(".error-msg")
//            .forEach(element => element.remove());

//    // show new errors
//    for (const key in errors) {
//        const input = document.querySelector(`[name="${key}"]`);

//        if (input) {
//            const msgDiv = document.createElement("div");
//            msgDiv.className = "error-msg";
//            msgDiv.style.color = "red";
//            msgDiv.textContent = errors[key].join(", ");
//            input.insertAdjacentElement("afterend", msgDiv);
//        }
//    }
//}
