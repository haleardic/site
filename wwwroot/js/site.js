document.addEventListener("DOMContentLoaded", function () {
    const favoriteButtons = document.querySelectorAll(".favorite-toggle");

    favoriteButtons.forEach(button => {
        button.addEventListener("click", function (e) {
            e.preventDefault();

            const productId = this.getAttribute("data-id");
            const icon = this.querySelector("i");

            fetch("/Favorite/Toggle", {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded"
                },
                body: `productId=${productId}`
            })
            .then(response => {
                if (!response.ok) throw new Error("Hata oluştu");

                // Toggle kalp ikonunu değiştir
                icon.classList.toggle("bi-heart");
                icon.classList.toggle("bi-heart-fill");
                icon.classList.toggle("text-danger");
            })
            .catch(error => {
                console.error("Favori ekleme/çıkarma hatası:", error);
                alert("Favorilere eklenirken bir hata oluştu.");
            });
        });
    });
});
