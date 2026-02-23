document.addEventListener("DOMContentLoaded", () => {
  const container = document.querySelector("#productsContainer");
  const searchBtn = document.querySelector("#searchBtn");
  const logoutBtn = document.querySelector("#logoutBtn");
  const cartBtn = document.querySelector("#cartBtn");
  const prevBtn = document.querySelector("#prevPage");
  const nextBtn = document.querySelector("#nextPage");
  const pageInfo = document.querySelector("#pageInfo");
  const ordersBtn = document.querySelector("#ordersBtn");

  let currentPage = 1;
  const pageSize = 8;
  let totalPages = 1;

  const token = localStorage.getItem("token");
  if (!token) {
    window.location.href = "login.html";
    return;
  }
  loadProducts();
  searchBtn.addEventListener("click", () => {
    currentPage = 1;
    loadProducts();
  });
  logoutBtn.addEventListener("click", () => {
    localStorage.removeItem("token");
    window.location.href = "login.html";
  });
  cartBtn.addEventListener("click", () => {
    window.location.href = "cart.html";
  });
  ordersBtn.addEventListener("click", () => {
    window.location.href = "orders.html";
  });
  prevBtn.addEventListener("click", () => {
    if (currentPage > 1) {
      currentPage--;
      loadProducts();
    }
  });
  nextBtn.addEventListener("click", () => {
    if (currentPage < totalPages) {
      currentPage++;
      loadProducts();
    }
  });

  function updatePaginationButtons() {
    prevBtn.disabled = currentPage === 1;
    nextBtn.disabled = currentPage === totalPages;
  }

  async function loadProducts() {
    const searchValue = document.querySelector("#searchInput").value;
    const minPrice = document.querySelector("#minPrice")?.value;
    const maxPrice = document.querySelector("#maxPrice")?.value;

    let url = `/customer/products?page=${currentPage}&pageSize=${pageSize}`;

    if (searchValue) url += `&search=${searchValue}`;
    if (minPrice) url += `&minPrice=${minPrice}`;
    if (maxPrice) url += `&maxPrice=${maxPrice}`;
    try {
      const result = await apiRequest(url);
      totalPages = Math.ceil(result.totalCount / pageSize);
      pageInfo.textContent = `Страница ${currentPage} из ${totalPages}`;
      renderProducts(result.items);
      updatePaginationButtons();
    } catch (error) {
      container.innerHTML = "<p>Ошибка загрузки товаров</p>";
    }
  }

  function renderProducts(products) {
    container.innerHTML = "";
    if (!products || products.length === 0) {
      container.innerHTML = "<p>Товары не найдены</p>";
      return;
    }
    products.forEach((product) => {
      const card = document.createElement("div");
      card.classList.add("product-card");
      card.innerHTML = `
      <img src="${product.imageUrl || "https://via.placeholder.com/150"}">
      <h3>${product.name}</h3>
      <p>${product.description || ""}</p>
      <div class="price">${product.price} ₴</div>
      <button class="add-to-cart">В корзину</button>
    `;
      card
        .querySelector(".add-to-cart")
        .addEventListener("click", () => addToCart(product));
      container.appendChild(card);
    });
  }

  function addToCart(product) {
    let cart = JSON.parse(localStorage.getItem("cart")) || [];

    const existing = cart.find((p) => p.id === product.id);

    if (existing) {
      existing.quantity++;
    } else {
      cart.push({
        id: product.id,
        name: product.name,
        price: product.price,
        quantity: 1,
      });
    }
    localStorage.setItem("cart", JSON.stringify(cart));
    alert("Товар добавлен в корзину");
  }
});
