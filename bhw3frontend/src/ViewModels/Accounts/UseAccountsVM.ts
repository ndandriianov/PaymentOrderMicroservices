import {type Account, GetAccounts, ReplenishAccount} from "../../Models/Account.ts";
import {useEffect, useState} from "react";
import {State} from "../../Models/State.ts";

export function UseAccountsVM() {
  const [accounts, setAccounts] = useState<Account[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const [openedAccount, setOpenedAccount] = useState<number | null>(null);
  const [replenishState, setReplenishState] = useState<State>(State.initial);
  const [amount, setAmount] = useState<number>(0);


  const FetchAccounts = async () => {
    setLoading(true);
    try {
      const fetchedAccounts = await GetAccounts();
      setAccounts(fetchedAccounts.sort((a, b) => a.id - b.id));
      setError(null);
    } catch (e) {
      setError(e instanceof Error ? e.message : String(e));
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    FetchAccounts();
  }, []);


  const OpenReplenish = (id: number) => setOpenedAccount(id);
  const CloseReplenish = () => {
    setOpenedAccount(null);
    setAmount(0);
  }

  const Replenish = async (id: number) => {
    setReplenishState(State.loading);
    try {
      await ReplenishAccount(id, amount);
      setReplenishState(State.success);
      FetchAccounts();
    } catch {
      setReplenishState(State.failure);
    } finally {
      setAmount(0);
    }
  }



  return { accounts, loading, error, refresh: FetchAccounts, openedAccount, replenishState, amount, setAmount, OpenReplenish, CloseReplenish, Replenish };
}