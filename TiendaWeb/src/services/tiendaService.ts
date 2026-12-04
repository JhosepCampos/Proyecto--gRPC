const API_URL = import.meta.env.VITE_API_URL;

export interface Producto {
    id: number;
    nombre: string;
    precio: number;
}

export interface Venta {
    id: number;
    productoId: number;
    nombreProducto: string;
    cantidad: number;
    precioUnitario: number;
    total: number;
    fecha: string;
}

export interface VentaResultado {
    exito: boolean;
    mensaje: string;
    totalPagado: number;
}

export interface PaginacionDto<T> {
    items: T[];
    paginaActual: number;
    totalPaginas: number;
    totalRegistros: number;
    tienePaginaAnterior: boolean;
    tienePaginaSiguiente: boolean;
}

export const tiendaService = {

    async obtenerProductosPaginados(pagina: number = 1): Promise<PaginacionDto<Producto>> {
        const res = await fetch(`${API_URL}/ProductosApi/paginado?pagina=${pagina}`, {
            cache: "no-store",
        });
        if (!res.ok) throw new Error("Error al cargar productos paginados");
        return res.json();
    },

    async obtenerVentasPaginadas(pagina: number = 1): Promise<PaginacionDto<Venta>> {
        const res = await fetch(`${API_URL}/VentasApi/paginado?pagina=${pagina}`, {
            cache: "no-store", // <-- Evita que el navegador use datos viejos en caché
        });
        if (!res.ok) throw new Error("Error al cargar ventas paginadas");
        return res.json();
    },

    async obtenerProductos(): Promise<Producto[]> {
        const res = await fetch(`${API_URL}/ProductosApi`);
        if (!res.ok) throw new Error("Error al cargar productos");
        return res.json();
    },

    async registrarCompra(productoId: number, cantidad: number): Promise<VentaResultado> {
        const res = await fetch(`${API_URL}/VentasApi`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ productoId, cantidad }),
        });
        const data = await res.json();
        if (!res.ok) throw new Error(data.mensaje || "Error al procesar la compra");
        return data;
    },

    async obtenerVentas(): Promise<Venta[]> {
        const res = await fetch(`${API_URL}/VentasApi`);
        if (!res.ok) throw new Error("Error al cargar historial de ventas");
        return res.json();
    },

    // POST: Crear producto
    async crearProducto(nombre: string, precio: number) {
        const res = await fetch(`${API_URL}/ProductosApi`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ nombre, precio }),
        });
        if (!res.ok) throw new Error("Error al crear producto");
        return res.json();
    },

    // PUT: Actualizar producto
    async actualizarProducto(id: number, nombre: string, precio: number) {
        const res = await fetch(`${API_URL}/ProductosApi/${id}`, {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ nombre, precio }),
        });
        if (!res.ok) throw new Error("Error al actualizar producto");
        return res.json();
    },

    // DELETE: Eliminar producto
    async eliminarProducto(id: number) {
        const res = await fetch(`${API_URL}/ProductosApi/${id}`, {
            method: "DELETE",
        });
        if (!res.ok) throw new Error("Error al eliminar producto");
        return res.json();
    },
};
