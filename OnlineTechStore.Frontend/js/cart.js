document.addEventListener("DOMContentLoaded", () => {
  const container = document.querySelector("#cartItems");
  const totalElement = document.querySelector("#totalPrice");
  const checkoutBtn = document.querySelector("#checkoutBtn");
  const backBtn = document.querySelector("#backBtn");

  loadCart();

  checkoutBtn.addEventListener("click", checkout);
  backBtn.addEventListener("click", () => {
    window.location.href = "index.html";
  });

  function loadCart() {
    const cart = JSON.parse(localStorage.getItem("cart")) || [];
    container.innerHTML = "";
    if (cart.length === 0) {
      container.innerHTML = "<p>Корзина пуста</p>";
      totalElement.textContent = "";
      return;
    }

    let total = 0;

    cart.forEach((item) => {
      total += item.price * item.quantity;
      const div = document.createElement("div");
      div.classList.add("cart-item");
      div.innerHTML = `
      <div class="cart-info">
        <strong>${item.name}</strong>
        <div>${item.price} ₴</div>
      </div>

      <div class="cart-controls">
        <button class="qty-btn minus">−</button>
        <span class="qty">${item.quantity}</span>
        <button class="qty-btn plus">+</button>
        <button class="delete-btn">✕</button>
      </div>
    `;
      div.querySelector(".plus").addEventListener("click", () => {
        changeQuantity(item.id, 1);
      });
      div.querySelector(".minus").addEventListener("click", () => {
        changeQuantity(item.id, -1);
      });
      div.querySelector(".delete-btn").addEventListener("click", () => {
        removeFromCart(item.id);
      });
      container.appendChild(div);
    });
    totalElement.textContent = "Итого: " + total.toFixed(2) + " ₴";
  }

  function changeQuantity(id, delta) {
    let cart = JSON.parse(localStorage.getItem("cart")) || [];
    const item = cart.find((p) => p.id === id);
    if (!item) return;
    item.quantity += delta;
    if (item.quantity <= 0) {
      cart = cart.filter((p) => p.id !== id);
    }
    localStorage.setItem("cart", JSON.stringify(cart));
    loadCart();
  }
  function removeFromCart(id) {
    let cart = JSON.parse(localStorage.getItem("cart")) || [];
    cart = cart.filter((item) => item.id !== id);
    localStorage.setItem("cart", JSON.stringify(cart));
    loadCart();
  }

  async function checkout() {
    const cart = JSON.parse(localStorage.getItem("cart")) || [];
    if (cart.length === 0) {
      alert("Корзина пуста");
      return;
    }
    const orderItems = cart.map((item) => ({
      productId: item.id,
      quantity: item.quantity,
    }));
    try {
      await apiRequest("/customer/orders", "POST", {
        items: orderItems,
      });
      alert("Заказ успешно создан!");
      localStorage.removeItem("cart");
      window.location.href = "index.html";
    } catch (error) {
      console.log(error.message);

      if (error.message.includes("Недостаточно")) {
        alert("Недостаточно товара на складе");
      } else {
        alert("Ошибка оформления заказа");
      }
    }
  }
});
