// Фото пользователей в системе нет, поэтому показываем инициалы
const COLORS = ["#2f6bff", "#16a34a", "#d97706", "#9333ea", "#0891b2", "#dc2626", "#4f46e5"];

export default function Avatar({ name, size = 40 }) {
  const text = name || "?";
  const parts = text.trim().split(" ");
  const initials = (parts[0][0] + (parts[1] ? parts[1][0] : "")).toUpperCase();

  let sum = 0;
  for (const ch of text) sum += ch.charCodeAt(0);

  return (
    <div
      className="avatar"
      style={{ width: size, height: size, background: COLORS[sum % COLORS.length], fontSize: size * 0.38 }}
    >
      {initials}
    </div>
  );
}
