import {GetOrders, type Order} from "../../Models/Orders.ts";
import {useEffect, useState} from "react";

export function UseOrdersVM() {
  const [orders, setOrders] = useState<Order[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const FetchedOrders = async () => {
    setLoading(true);
    try {
      const fetchedOrders = await GetOrders();
      setOrders(fetchedOrders.sort((a, b) => a.userId- b.userId));
      setError(null);
    } catch (e) {
      setError(e instanceof Error ? e.message : String(e));
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    FetchedOrders();
  }, []);

  return {orders, loading, error, refresh: FetchedOrders};
}