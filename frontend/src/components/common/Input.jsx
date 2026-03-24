export default function Input({ error, ...props }) {
  return <input className={`input ${error ? "input-error" : ""}`} {...props} />;
}
