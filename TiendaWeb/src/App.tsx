import { useEffect, useState } from "react";
import { tiendaService, type Producto, type Venta, type PaginacionDto } from "./services/tiendaService";
import { ProductosView } from "./Pages/ProductosView";
import { VentasView } from "./Pages/VentasView";

const paginacionInicial = {
  items: [], paginaActual: 1, totalPaginas: 1, totalRegistros: 0,
  tienePaginaAnterior: false, tienePaginaSiguiente: false,
};

export default function App() {
  const [vista, setVista] = useState<"productos" | "ventas">("productos");
  const [pagina, setPagina] = useState(1);
  const [paginaVentas, setPaginaVentas] = useState(1);
  const [paginacion, setPaginacion] = useState<PaginacionDto<Producto>>(paginacionInicial);
  const [paginacionVentas, setPaginacionVentas] = useState<PaginacionDto<Venta>>(paginacionInicial);
  const [mensaje, setMensaje] = useState("");
  const [cargando, setCargando] = useState(true);

  const cargarDatos = async (pagProd: number = pagina, pagVen: number = paginaVentas) => {
    try {
      if (paginacion.items.length === 0) setCargando(true);
      const [dataProd, dataVentas] = await Promise.all([
        tiendaService.obtenerProductosPaginados(pagProd),
        tiendaService.obtenerVentasPaginadas(pagVen),
      ]);
      setPaginacion(dataProd);
      setPaginacionVentas(dataVentas);
    } catch (err) {
      setMensaje("❌ " + (err instanceof Error ? err.message : "Error de conexión"));
    } finally {
      setCargando(false);
    }
  };


  useEffect(() => { cargarDatos(pagina, paginaVentas); }, [pagina, paginaVentas]);

  return (
    <div style={{ fontFamily: "system-ui, sans-serif", minHeight: "100vh", background: "#121212", color: "#fff" }}>
      <nav style={{ background: "#1e1e2f", padding: "16px 32px", display: "flex", justifyContent: "space-between", alignItems: "center" }}>
        <h2 style={{ margin: 0 }}>🖥️ Tienda Accesorios (Gateway + gRPC)</h2>
        <div style={{ display: "flex", gap: 10 }}>
          <button onClick={() => setVista("productos")} style={{ padding: "8px 16px", background: vista === "productos" ? "#4f46e5" : "#2d2d44", color: "#fff", border: "none", borderRadius: 6, cursor: "pointer" }}>
            📦 Productos ({paginacion.totalRegistros})
          </button>
          <button onClick={() => setVista("ventas")} style={{ padding: "8px 16px", background: vista === "ventas" ? "#4f46e5" : "#2d2d44", color: "#fff", border: "none", borderRadius: 6, cursor: "pointer" }}>
            🛒 Ventas ({paginacionVentas.totalRegistros})
          </button>
        </div>
      </nav>

      <main style={{ maxWidth: 1000, margin: "0 auto", padding: 24 }}>
        {mensaje && <div style={{ padding: 12, background: "#1e3a5f", borderRadius: 6, marginBottom: 20 }}>{mensaje}</div>}
        {cargando ? (
          <p>Cargando...</p>
        ) : vista === "productos" ? (
          <ProductosView paginacion={paginacion} pagina={pagina} setPagina={setPagina} onRecargar={() => cargarDatos(pagina, paginaVentas)} onMensaje={setMensaje} />
        ) : (
          <VentasView paginacion={paginacionVentas} pagina={paginaVentas} setPagina={setPaginaVentas} />
        )}
      </main>
    </div>
  );
}
