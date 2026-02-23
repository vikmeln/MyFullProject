document.addEventListener("DOMContentLoaded", async () => {
  const container = document.querySelector("#ordersContainer");
  const backBtn = document.querySelector("#backToCatalog");

  backBtn.addEventListener("click", () => {
    window.location.href = "index.html";
  });

  try {
    const orders = await apiRequest("/customer/orders");
    if (!orders || orders.length === 0) {
      container.innerHTML = "<p>У вас пока нет заказов</p>";
      return;
    }
    orders.forEach((order) => {
      const div = document.createElement("div");
      const date = new Date(order.createdAt + "Z");
      const localDate = date.toLocaleString("ru-RU", {
        day: "2-digit",
        month: "2-digit",
        year: "numeric",
        hour: "2-digit",
        minute: "2-digit",
      });
      let cancelButton = "";

      if (order.status === "Created" || order.status === "Paid") {
        cancelButton = `<button class="cancel-btn" data-id="${order.id}">Отменить заказ</button>`;
      }
      div.classList.add("order-card");
      div.innerHTML = `
        <h3>Заказ</h3>
        <p><strong>Статус:</strong> ${order.status}</p>
        <p><strong>Дата:</strong> ${localDate}</p>
        <p><strong>Сумма:</strong> ${order.totalPrice} ₴</p>
        ${cancelButton}
      `;
      container.appendChild(div);
      const cancelBtn = div.querySelector(".cancel-btn");

      if (cancelBtn) {
        cancelBtn.addEventListener("click", async () => {
          if (!confirm("Вы уверены, что хотите отменить заказ?")) return;

          try {
            await apiRequest(`/customer/orders/${order.id}/cancel`, "PATCH");
            alert("Заказ отменён");
            location.reload();
          } catch (error) {
            alert("Ошибка отмены заказа");
          }
        });
      }
    });
  } catch (error) {
    container.innerHTML = "<p>Ошибка загрузки заказов</p>";
  }
});
