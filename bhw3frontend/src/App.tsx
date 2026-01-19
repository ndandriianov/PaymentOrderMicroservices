import React from "react";
import {AccountsView} from "./Views/Accounts/AccountsView.tsx";
import {UseAccountsVM} from "./ViewModels/Accounts/UseAccountsVM.ts";
import CreateAccountView from "./Views/Accounts/CreateAccountView.tsx";
import OrdersView from "./Views/Orders/OrdersView.tsx";
import {UseOrdersVM} from "./ViewModels/Orders/UseOrdersVM.ts";
import CreateOrderView from "./Views/Orders/CreateOrderView.tsx";
import {UseCreateAccountVM} from "./ViewModels/Accounts/UseCreateAccountVM.ts";
import {UseCreateOrderVM} from "./ViewModels/Orders/UseCreateOrderVM.ts";

const App: React.FC =  () => {
  const accountsVM = UseAccountsVM();
  const createAccountVM = UseCreateAccountVM(accountsVM.refresh);
  const ordersVM = UseOrdersVM();
  const createOrderVM = UseCreateOrderVM(ordersVM.refresh);

  return (
    <div>
      <AccountsView
        accounts={accountsVM.accounts}
        loading={accountsVM.loading}
        error={accountsVM.error}
        onRefresh={accountsVM.refresh}
        openedAccount={accountsVM.openedAccount}
        replenishState={accountsVM.replenishState}
        amount={accountsVM.amount}
        setAmount={accountsVM.setAmount}
        OpenReplenish={accountsVM.OpenReplenish}
        CloseReplenish={accountsVM.CloseReplenish}
        Replenish={accountsVM.Replenish}
      />

      <CreateAccountView state={createAccountVM.state} createAccount={createAccountVM.createAccount}/>

      <OrdersView orders={ordersVM.orders} loading={ordersVM.loading} error={ordersVM.error} onRefresh={ordersVM.refresh}/>

      <CreateOrderView
        state={createOrderVM.state}
        createOrder={createOrderVM.createOrder}
        userId={createOrderVM.userId}
        setUserId={createOrderVM.setUserId}
        amount={createOrderVM.amount}
        setAmount={createOrderVM.setAmount}
        description={createOrderVM.description}
        setDescription={createOrderVM.setDescription}
      />
    </div>
  );
};

export default App;
