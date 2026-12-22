// Адрес бэкенда: dotnet run (http) -> 5027, Docker -> 8080
// для Docker создай файл .env (см. .env.example)
const API_URL = import.meta.env.VITE_API_URL || "http://localhost:5027/api/v1";
export const HUB_URL = import.meta.env.VITE_HUB_URL || "http://localhost:5027/hubs/messages";

export function getToken() {
  return localStorage.getItem("token");
}

export function setToken(token) {
  if (token) localStorage.setItem("token", token);
  else localStorage.removeItem("token");
}

// Id и роль приходят в ответе при входе
export function saveUser(data) {
  localStorage.setItem("user", JSON.stringify({ userId: data.userId, role: data.role }));
}

export function getUser() {
  try {
    return JSON.parse(localStorage.getItem("user")) || { userId: "", role: "" };
  } catch {
    return { userId: "", role: "" };
  }
}

export function logoutLocal() {
  setToken(null);
  localStorage.removeItem("user");
}

// Одна функция для всех запросов. Возвращает { ok, status, message, errors, data }
export async function request(method, url, body) {
  const headers = { "Content-Type": "application/json" };
  const token = getToken();
  if (token) headers["Authorization"] = "Bearer " + token;

  try {
    const res = await fetch(API_URL + url, {
      method,
      headers,
      body: body ? JSON.stringify(body) : undefined,
    });

    let json = null;
    try {
      json = await res.json();
    } catch {
      // ответ без тела
    }

    // токен истёк или пользователя заблокировали: выходим на страницу входа
    if (res.status === 401 && token) {
      logoutLocal();
      window.location.reload();
    }

    return {
      ok: res.ok,
      status: res.status,
      message: json?.message || (res.ok ? "" : "Ошибка запроса (" + res.status + ")"),
      errors: json?.errors || [],
      data: json?.data,
    };
  } catch {
    return { ok: false, status: 0, message: "Нет связи с сервером. Запущен ли бэкенд?", errors: [], data: null };
  }
}

// Загрузка файла к сообщению или ответу (форма, а не JSON)
export async function upload(file, messageId, replyId) {
  const form = new FormData();
  form.append("file", file);
  if (messageId) form.append("messageId", messageId);
  if (replyId) form.append("replyId", replyId);

  try {
    const res = await fetch(API_URL + "/attachments", {
      method: "POST",
      headers: { Authorization: "Bearer " + getToken() },
      body: form,
    });
    const json = await res.json().catch(() => null);
    return { ok: res.ok, message: [json?.message, ...(json?.errors || [])].filter(Boolean).join(": ") };
  } catch {
    return { ok: false, message: "Нет связи с сервером" };
  }
}

// Скачивание файла: нужен токен, поэтому обычной ссылкой нельзя
export async function download(id, fileName) {
  const res = await fetch(API_URL + "/attachments/" + id, {
    headers: { Authorization: "Bearer " + getToken() },
  });
  if (!res.ok) {
    alert("Не удалось скачать файл (" + res.status + ")");
    return;
  }
  const url = URL.createObjectURL(await res.blob());
  const link = document.createElement("a");
  link.href = url;
  link.download = fileName;
  link.click();
  URL.revokeObjectURL(url);
}
