export default function Select({ children, error, ...props }) {
  return (
    <select className={`input ${error ? "input-error" : ""}`} {...props}>
      {children}
    </select>
  );
}
