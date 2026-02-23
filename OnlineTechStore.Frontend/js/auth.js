document.addEventListener("DOMContentLoaded", () => {
  const registerForm = document.querySelector("#registerForm");
  const loginForm = document.querySelector("#loginForm");

  if (registerForm) {
    registerForm.addEventListener("submit", async (event) => {
      event.preventDefault();

      const email = document.querySelector("#regEmail").value;
      const password = document.querySelector("#regPassword").value;
      const message = document.querySelector("#registerMessage");
      message.textContent = "";
      message.className = "message";
      try {
        await apiRequest("/auth/register", "POST", {
          email,
          password,
        });
        message.textContent = "Регистрация успешна!";
        message.classList.add("success");
        setTimeout(() => {
          window.location.href = "login.html";
        }, 1500);
      } catch (error) {
        message.textContent = "Ошибка регистрации";
        message.classList.add("error");
      }
    });
  }

  if (loginForm) {
    loginForm.addEventListener("submit", async (event) => {
      event.preventDefault();

      const email = document.querySelector("#loginEmail").value;
      const password = document.querySelector("#loginPassword").value;
      const message = document.querySelector("#loginMessage");
      message.textContent = "";
      message.className = "message";

      try {
        const result = await apiRequest("/auth/login", "POST", {
          email,
          password,
        });

        localStorage.setItem("token", result.token);
        const payload = JSON.parse(atob(result.token.split(".")[1]));

        message.textContent = "Вход выполнен успешно!";
        message.classList.add("success");
        setTimeout(() => {
          const role =
            payload.role ||
            payload[
              "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
            ];

          if (role === "Admin") {
            window.location.href = "admin.html";
          } else {
            window.location.href = "index.html";
          }
        }, 800);
      } catch (error) {
        message.textContent = "Неверный email или пароль";
        message.classList.add("error");
      }
    });
  }
});
