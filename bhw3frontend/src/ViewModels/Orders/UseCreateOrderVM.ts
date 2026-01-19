import {State} from "../../Models/State.ts";
import {useState} from "react";
import {CreateOrder} from "../../Models/Orders.ts";

export function UseCreateOrderVM(onOrderCreated: () => void) {
  const [state, setState] = useState<State>(State.initial);
  const [userId, setUserId] = useState<string>("");
  const [amount, setAmount] = useState<string>("");
  const [description, setDescription] = useState<string>("");

  const handleCreate = async () => {
    setState(State.loading);
    try {
      const result = await CreateOrder(Number(userId),Number(amount), description === "" ? null : description);
      if (result === State.success) onOrderCreated();
      setState(result);
    } catch {
      setState(State.failure)
    } finally {
      setUserId("");
      setAmount("");
      setDescription("");
    }
  }

  return {state, createOrder: handleCreate, userId, setUserId, amount, setAmount, description, setDescription};
}