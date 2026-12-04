import { useState } from "react";
import { tiendaService, type Producto, type PaginacionDto } from "../services/tiendaService";

interface Props {
  paginacion: PaginacionDto<Producto>;
  pagina: number;
  setPagina: (p: number) => void;
  onRecargar: () => void;
  onMensaje: (msg: string) => void;
}

export function ProductosView({ paginacion, pagina, setPagina, onRecargar, onMensaje }: Props) {
  const [editandoId, setEditandoId] = useState<number | null>(null);
  const [nombre, setNombre] = useState("");
  const [precio, setPrecio] = useState("");

  const limpiar = () => {
    setEditandoId(null);
    setNombre("");
    setPrecio("");
  };

  const handleGuardar = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!nombre.trim() || Number(precio) <= 0) {
      onMensaje("⚠️ Ingresa un nombre válido y un precio mayor a 0.");
      return;
    }
    try {
      const res = editandoId === null
        ? await tiendaService.crearProducto(nombre, Number(precio))
        : await tiendaService.actualizarProducto(editandoId, nombre, Number(precio));
      onMensaje("✅ " + res.mensaje);
      limpiar();
      onRecargar();
    } catch (err) {
      onMensaje("❌ " + (err instanceof Error ? err.message : "Error al guardar"));
    }
  };

  const handleEliminar = async (id: number) => {
    if (!confirm("¿Seguro que deseas eliminar este producto?")) return;
    try {
      const res = await tiendaService.eliminarProducto(id);
      onMensaje("🗑️ " + res.mensaje);
      onRecargar();
    } catch (err) {
      onMensaje("❌ " + (err instanceof Error ? err.message : "Error al eliminar"));
    }
  };

  const handleComprar = async (id: number) => {
    try {
      onMensaje("Procesando compra...");
      const res = await tiendaService.registrarCompra(id, 1);
      await onRecargar(); // 1. Primero actualiza los contadores y tablas
      onMensaje(`🛒 ${res.mensaje} Total: S/ ${res.totalPagado.toFixed(2)}`); // 2. Al final pone el mensaje verde
    } catch (err) {
      onMensaje("❌ " + (err instanceof Error ? err.message : "Error al comprar"));
    }
  };


  return (
    <div>
      <form onSubmit={handleGuardar} style={{ background: "#1e1e2f", padding: 16, borderRadius: 8, marginBottom: 20, display: "flex", gap: 10 }}>
        <input type="text" placeholder="Nombre" value={nombre} onChange={(e) => setNombre(e.target.value)} style={{ padding: 8, flex: 1 }} />
        <input type="number" step="0.01" placeholder="Precio" value={precio} onChange={(e) => setPrecio(e.target.value)} style={{ padding: 8, width: 120 }} />
        <button type="submit" style={{ padding: "8px 16px" }}>{editandoId ? "Actualizar" : "Guardar"}</button>
        {editandoId && <button type="button" onClick={limpiar}>Cancelar</button>}
      </form>

      <table style={{ width: "100%", borderCollapse: "collapse", background: "#1e1e2f" }}>
        <thead>
          <tr style={{ background: "#2d2d44", textAlign: "left" }}>
            <th style={{ padding: 10 }}>ID</th>
            <th style={{ padding: 10 }}>Nombre</th>
            <th style={{ padding: 10 }}>Precio</th>
            <th style={{ padding: 10 }}>Acciones</th>
          </tr>
        </thead>
        <tbody>
          {paginacion.items.map((p) => (
            <tr key={p.id} style={{ borderBottom: "1px solid #2d2d44" }}>
              <td style={{ padding: 10 }}>{p.id}</td>
              <td style={{ padding: 10 }}>{p.nombre}</td>
              <td style={{ padding: 10 }}>S/ {p.precio.toFixed(2)}</td>
              <td style={{ padding: 10, display: "flex", gap: 6 }}>
                <button onClick={() => { setEditandoId(p.id); setNombre(p.nombre); setPrecio(p.precio.toString()); }}>✏️</button>
                <button onClick={() => handleEliminar(p.id)}>🗑️</button>
                <button onClick={() => handleComprar(p.id)} style={{ background: "#4f46e5", color: "#fff", border: "none", padding: "4px 10px" }}>Comprar 1</button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      <div style={{ display: "flex", justifyContent: "space-between", marginTop: 15 }}>
        <button disabled={!paginacion.tienePaginaAnterior} onClick={() => setPagina(pagina - 1)}>⬅️ Anterior</button>
        <span>Página {paginacion.paginaActual} de {paginacion.totalPaginas}</span>
        <button disabled={!paginacion.tienePaginaSiguiente} onClick={() => setPagina(pagina + 1)}>Siguiente ➡️</button>
      </div>
    </div>
  );
}
