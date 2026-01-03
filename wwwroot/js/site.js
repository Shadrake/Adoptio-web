document.addEventListener("DOMContentLoaded", function () {
    /* ==============================
       MENÚ HAMBURGUESA (MÓVIL)
       - En escritorio se abre con :hover (CSS)
       - En móvil se abre con click y clase .home-show
       ============================== */
    const btn = document.getElementById("hamburgerBtn");
    const menu = document.getElementById("mobileMenu");

    if (btn && menu) {
        btn.addEventListener("click", function (e) {
            e.stopPropagation();
            this.classList.toggle("active");
            menu.classList.toggle("home-show");
        });

        // Cerrar menú al hacer click fuera
        document.addEventListener("click", function (event) {
            if (!btn.contains(event.target) &&
                !menu.contains(event.target) &&
                menu.classList.contains("home-show")) {
                btn.classList.remove("active");
                menu.classList.remove("home-show");
            }
        });

        // Cerrar menú al hacer click en un enlace
        const menuLinks = menu.querySelectorAll("a");
        menuLinks.forEach(link => {
            link.addEventListener("click", function () {
                btn.classList.remove("active");
                menu.classList.remove("home-show");
            });
        });
    }

    // Carrusel adopciones urgentes
    const urgentAnimals = [
        { name: "Luna", age: "2 años" },
        { name: "Max", age: "1 año" },
        { name: "Kira", age: "3 años" },
        { name: "Rocky", age: "4 años" },
        { name: "Nala", age: "8 meses" },
        { name: "Toby", age: "5 años" }
    ];

    const prevBtn = document.getElementById("urgentPrev");
    const nextBtn = document.getElementById("urgentNext");
    const cards = Array.from(document.querySelectorAll(".home-urgent-card"));

    if (prevBtn && nextBtn && cards.length === 3 && urgentAnimals.length > 0) {
        let startIndex = 0;

        function renderCards() {
            for (let i = 0; i < cards.length; i++) {
                const animal = urgentAnimals[(startIndex + i) % urgentAnimals.length];
                const nameElement = cards[i].querySelector(".urgent-name");
                const ageElement = cards[i].querySelector(".urgent-age");

                if (nameElement && ageElement && animal) {
                    nameElement.textContent = animal.name;
                    ageElement.textContent = animal.age;
                }
            }
        }

        renderCards();

        prevBtn.addEventListener("click", function () {
            startIndex = (startIndex - 1 + urgentAnimals.length) % urgentAnimals.length;
            renderCards();
        });

        nextBtn.addEventListener("click", function () {
            startIndex = (startIndex + 1) % urgentAnimals.length;
            renderCards();
        });
    }

    // Nuevas amistades: historias
    const friendStories = [
        "Luna fue rescatada de la calle y busca una familia tranquila que la quiera mucho.",
        "Max es un cachorro muy juguetón al que le encantan los paseos por el parque.",
        "Kira es una perrita muy cariñosa que se lleva bien con otros animales.",
        "Rocky es un perro mayor pero con mucha energía y ganas de compañía.",
        "Nala es una gatita curiosa y mimosa que adora dormir al sol."
    ];

    const friendsPrevBtn = document.getElementById("friendsPrev");
    const friendsNextBtn = document.getElementById("friendsNext");
    const friendsStoryEl = document.getElementById("friendsStory");

    if (friendsPrevBtn && friendsNextBtn && friendsStoryEl && friendStories.length > 0) {
        let friendIndex = 0;

        function renderFriend() {
            friendsStoryEl.textContent = friendStories[friendIndex];
        }

        renderFriend();

        friendsPrevBtn.addEventListener("click", function () {
            friendIndex = (friendIndex - 1 + friendStories.length) % friendStories.length;
            renderFriend();
        });

        friendsNextBtn.addEventListener("click", function () {
            friendIndex = (friendIndex + 1) % friendStories.length;
            renderFriend();
        });
    }
});
