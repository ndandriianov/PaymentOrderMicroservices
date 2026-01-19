import {State} from "./State.ts";

export interface Account {
  id: number
  balance: number
}

const base = import.meta.env.VITE_API_BASE || "http://localhost:8000/";

export async function CreateAccount(id: number): Promise<State> {
  const res = await fetch(base + `api/create-account?id=${id}`, {method: "POST"});

  switch(res.status) {
    case 201: return State.success;
    case 409: return State.conflict;
    default: return State.failure;
  }
}

export async function ReplenishAccount(id: number, amount: number): Promise<boolean> {
  const res = await fetch(base + `api/replenish-account?id=${id}&amount=${amount}`, {method: "POST"});
  return res.ok;
}

export async function GetAccountBalance(id: number): Promise<number> { // скорее всего не понадобится
  const res = await fetch(base + `api/account-balance/${id}`);
  if (!res.ok) throw new Error(`${id} not found`);
  return res.json();
}

export async function GetAccounts(): Promise<Account[]> {
  const res = await fetch(base + "api/accounts")
  if (!res.ok) throw new Error("Error fetching accounts")
  return res.json()
}