import {useState} from "react";
import {State} from "../../Models/State.ts";
import {CreateAccount} from "../../Models/Account.ts";

export function UseCreateAccountVM(onAccountCreated: () => void) {
  const [state, setState] = useState<State>(State.initial)

  const handleCreate = async (id: number) => {
    setState(State.loading);
    try {
      const result = await CreateAccount(id)
      if (result === State.success) onAccountCreated();
      setState(result)
    } catch {
      setState(State.failure)
    }
  }

  return {state, createAccount: handleCreate};
}