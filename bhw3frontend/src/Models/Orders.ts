import {State} from "./State.ts";

export interface Order {
  id: string;
  userId: number;
  amount: number;
  description: string | null;
  status: OrderStatus;
}

export enum OrderStatus {
  New,
  Finished,
  Cancelled
}

export function MapOrderStatus(orderStatus: OrderStatus): string {
  switch (orderStatus) {
    case OrderStatus.New: return "New";
    case OrderStatus.Finished: return "Finished";
    case OrderStatus.Cancelled: return "Cancelled";
  }
}

const base = import.meta.env.VITE_API_BASE || "http://localhost:8000/";

export async function CreateOrder(userId: number, amount: number, description: string | null): Promise<State> {
  const res = await fetch(base + "api/create-order", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ userId, amount, description })}
  );

  return res.ok ? State.success : State.failure;
}

export async function GetOrders(): Promise<Order[]> {
  const res = await fetch(base + "api/orders");
  if (!res.ok) throw new Error("Error getting orders");
  return await res.json();
}