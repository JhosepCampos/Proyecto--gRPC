import { type Venta, type PaginacionDto } from "../services/tiendaService";

interface Props {
  paginacion: PaginacionDto<Venta>;
  pagina: number;
  setPagina: (p: number) => void;
}

export function VentasView({ paginacion, pagina, setPagina }: Props) {
  return (
    <div>
      <h2>Historial de Ventas (VentasBD)</h2>
      <table style={{ width: "100%", borderCollapse: "collapse", background: "#1e1e2f" }}>
        <thead>
          <tr style={{ background: "#2d2d44", textAlign: "left" }}>
            <th style={{ padding: 10 }}>ID</th>
            <th style={{ padding: 10 }}>Producto</th>
            <th style={{ padding: 10 }}>Cantidad</th>
            <th style={{ padding: 10 }}>Unitario</th>
            <th style={{ padding: 10 }}>Total</th>
            <th style={{ padding: 10 }}>Fecha</th>
          </tr>
        </thead>
        <tbody>
          {paginacion.items.map((v) => (
            <tr key={v.id} style={{ borderBottom: "1px solid #2d2d44" }}>
              <td style={{ padding: 10 }}>#{v.id}</td>
              <td style={{ padding: 10 }}>{v.nombreProducto}</td>
              <td style={{ padding: 10 }}>{v.cantidad}</td>
              <td style={{ padding: 10 }}>S/ {v.precioUnitario.toFixed(2)}</td>
              <td style={{ padding: 10 }}>S/ {v.total.toFixed(2)}</td>
              <td style={{ padding: 10 }}>{v.fecha}</td>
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
