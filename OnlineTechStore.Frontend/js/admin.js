let editingProductId = null;

document.addEventListener("DOMContentLoaded", async () => {
  const token = localStorage.getItem("token");

  if (!token) {
    window.location.href = "login.html";
    return;
  }

  if (!isAdmin()) {
    alert("Доступ только для администратора");
    window.location.href = "index.html";
    return;
  }

  document.getElementById("logoutBtn").onclick = () => {
    localStorage.removeItem("token");
    window.location.href = "login.html";
  };

  initTabs();
  initForm();

  await loadProducts();
  await loadUsers();
  await loadOrders();
});

function isAdmin() {
  try {
    const token = localStorage.getItem("token");
    const payload = JSON.parse(atob(token.split(".")[1]));

    return (
      payload.role === "Admin" ||
      payload[
        "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
      ] === "Admin"
    );
  } catch {
    return false;
  }
}

function initTabs() {
  const buttons = document.querySelectorAll(".nav-btn");
  const tabs = document.querySelectorAll(".admin-tab");

  buttons.forEach((btn) => {
    btn.addEventListener("click", () => {
      buttons.forEach((b) => b.classList.remove("active"));
      tabs.forEach((t) => t.classList.remove("active"));

      btn.classList.add("active");
      document.getElementById(btn.dataset.tab + "Tab").classList.add("active");

      if (btn.dataset.tab === "add" && !editingProductId) {
        resetForm();
      }
    });
  });
}

function initForm() {
  const form = document.getElementById("productForm");

  form.addEventListener("submit", async (e) => {
    e.preventDefault();

    const data = {
      name: document.getElementById("name").value,
      price: Number(document.getElementById("price").value),
      stock: Number(document.getElementById("stock").value),
      description: document.getElementById("description").value,
      imageUrl: document.getElementById("imageUrl").value,
    };

    try {
      if (editingProductId) {
        await apiRequest(`/admin/products/${editingProductId}`, "PUT", data);
        alert("Товар обновлён");
      } else {
        await apiRequest("/admin/products", "POST", data);
        alert("Товар добавлен");
      }

      resetForm();
      await loadProducts();
    } catch (error) {
      alert(error.message);
    }
  });
}

function resetForm() {
  const form = document.getElementById("productForm");

  form.reset();
  editingProductId = null;

  document.getElementById("formTitle").innerText = "Добавить";
  document.getElementById("submitBtn").innerText = "Сохранить";
}

async function loadProducts() {
  const container = document.getElementById("productsContainer");

  try {
    const result = await apiRequest("/admin/products?page=1&pageSize=100");
    const products = result?.items || [];

    container.innerHTML = "";

    if (products.length === 0) {
      container.innerHTML = "<p>Нет товаров</p>";
      return;
    }

    products.forEach((p) => {
      const card = document.createElement("div");
      card.className = "admin-card";

      card.innerHTML = `
        <img src="${p.imageUrl || "https://via.placeholder.com/120"}">
        <h3>${p.name}</h3>
        <p>Цена: ${p.price} ₴</p>
        <p>Количество: ${p.stock}</p>
        <p>Активен: ${p.isActive ? "Да" : "Нет"}</p>
        <div class="admin-actions">
          <button class="edit-btn">✏️</button>
          <button class="delete-btn">
            ${p.isActive ? "Деактивировать" : "Активировать"}
          </button>
        </div>
      `;

      card.querySelector(".edit-btn").onclick = () => {
        editingProductId = p.id;

        document.getElementById("name").value = p.name;
        document.getElementById("price").value = p.price;
        document.getElementById("stock").value = p.stock;
        document.getElementById("description").value = p.description;
        document.getElementById("imageUrl").value = p.imageUrl;

        document.getElementById("formTitle").innerText = "Редактировать товар";
        document.getElementById("submitBtn").innerText = "Обновить";

        document.querySelector('[data-tab="add"]').click();
      };

      card.querySelector(".delete-btn").onclick = async () => {
        try {
          await apiRequest(`/admin/products/${p.id}`, "PUT", {
            name: p.name,
            price: p.price,
            stock: p.stock,
            description: p.description,
            imageUrl: p.imageUrl,
            isActive: !p.isActive,
          });

          await loadProducts();
        } catch (error) {
          alert(error.message);
        }
      };

      container.appendChild(card);
    });
  } catch {
    container.innerHTML = "<p>Ошибка загрузки товаров</p>";
  }
}

async function loadUsers() {
  const container = document.getElementById("usersContainer");

  try {
    const users = await apiRequest("/admin/users");

    container.innerHTML = "";

    if (!users || users.length === 0) {
      container.innerHTML = "<p>Нет пользователей</p>";
      return;
    }

    users.forEach((u) => {
      const card = document.createElement("div");
      card.className = "admin-card";

      card.innerHTML = `
        <strong>${u.email}</strong>
        <p>ID: ${u.id}</p>
      `;

      container.appendChild(card);
    });
  } catch {
    container.innerHTML = "<p>Ошибка загрузки пользователей</p>";
  }
}

async function loadOrders() {
  const container = document.getElementById("ordersContainer");

  try {
    const orders = await apiRequest("/admin/orders");

    container.innerHTML = "";

    if (!orders || orders.length === 0) {
      container.innerHTML = "<p>Нет заказов</p>";
      return;
    }

    orders.forEach((o) => {
      const card = document.createElement("div");
      card.className = "admin-card";

      card.innerHTML = `
        <h3>Заказ №${o.id}</h3>
        <p>Сумма: ${o.totalPrice} ₴</p>
        <p>Статус: ${o.status}</p>
        <select class="status-select">
          <option>Created</option>
          <option>Paid</option>
          <option>Shipped</option>
          <option>Completed</option>
          <option>Cancelled</option>
        </select>
        <button class="update-btn">Обновить</button>
      `;

      const select = card.querySelector(".status-select");
      select.value = o.status;

      card.querySelector(".update-btn").onclick = async () => {
        try {
          const statusMap = {
            Created: 0,
            Paid: 1,
            Shipped: 2,
            Completed: 3,
            Cancelled: 4,
          };

          await apiRequest(`/admin/orders/${o.id}/status`, "PATCH", {
            status: statusMap[select.value],
          });

          alert("Статус обновлён");
          await loadOrders();
        } catch (error) {
          alert(error.message);
        }
      };

      container.appendChild(card);
    });
  } catch {
    container.innerHTML = "<p>Ошибка загрузки заказов</p>";
  }
}
