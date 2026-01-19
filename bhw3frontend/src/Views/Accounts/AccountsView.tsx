import type { Account } from "../../Models/Account.ts";
import { State } from "../../Models/State.ts";
import {type FC, useState} from "react";
import {Box, Button, Card, CardActions, CardContent, CircularProgress, Collapse, IconButton, List,
  ListItem, Snackbar, TextField, Typography} from "@mui/material";
import RefreshIcon from "@mui/icons-material/Refresh";
import CloseIcon from "@mui/icons-material/Close";
import ExpandMoreIcon from "@mui/icons-material/ExpandMore";
import ExpandLessIcon from "@mui/icons-material/ExpandLess";
import AddCircleIcon from "@mui/icons-material/AddCircle";
import RemoveCircleIcon from "@mui/icons-material/RemoveCircle";


interface AccountsViewProps {
  accounts: Account[];
  loading: boolean;
  error: string | null;
  onRefresh: () => void;
  openedAccount: number | null;
  replenishState: State;
  amount: number;
  setAmount: (amount: number) => void;
  OpenReplenish: (id: number) => void;
  CloseReplenish: () => void;
  Replenish: (id: number) => void;
}

export const AccountsView: FC<AccountsViewProps> = ({
                                                      accounts, loading, error, onRefresh, openedAccount, replenishState,
                                                      amount, setAmount, OpenReplenish, CloseReplenish, Replenish
                                                    }) => {
  const [collapsed, setCollapsed] = useState(false);

  return (
    <Box sx={{ maxWidth: 600, margin: "32px auto" }}>
      <Box sx={{ display: "flex", alignItems: "center", mb: 2, cursor: "pointer" }}>
        {collapsed && <AddCircleIcon color="primary" sx={{ mr: 1 }} />}
        {collapsed || <RemoveCircleIcon color="primary" sx={{ mr: 1 }} />}
        <Typography
          variant="h4"
          sx={{ flexGrow: 1, userSelect: "none" }}
          onClick={() => setCollapsed(v => !v)}
        >
          Счета
        </Typography>
        <IconButton onClick={() => setCollapsed(v => !v)}>
          {collapsed ? <ExpandMoreIcon /> : <ExpandLessIcon />}
        </IconButton>
        <IconButton color="primary" onClick={onRefresh} disabled={loading}>
          <RefreshIcon />
        </IconButton>
        {loading && <CircularProgress size={28} sx={{ ml: 2 }} />}
      </Box>

      <Snackbar
        open={!!error}
        autoHideDuration={4000}
        message={error}
        action={
          <IconButton size="small" color="inherit" onClick={CloseReplenish}>
            <CloseIcon fontSize="small" />
          </IconButton>
        }
      />

      <Collapse in={!collapsed}>
        <List>
          {accounts.map(acc => (
            <ListItem key={acc.id} disableGutters sx={{ mb: 2 }}>
              <Card sx={{ width: "100%", bgcolor: openedAccount === acc.id ? "#f5f5f5" : "white", boxShadow: openedAccount === acc.id ? 6 : 1 }}>
                <CardContent>
                  <Typography variant="h6" component="div" gutterBottom>
                    ID: {acc.id}
                  </Typography>
                  <Typography variant="subtitle1" color="text.secondary">
                    Баланс: {acc.balance}
                  </Typography>
                </CardContent>
                <CardActions>
                  {openedAccount === null && (
                    <Button
                      variant="contained"
                      onClick={() => OpenReplenish(acc.id)}
                    >
                      Пополнить баланс
                    </Button>
                  )}
                </CardActions>
                <Collapse in={openedAccount === acc.id}>
                  <CardContent>
                    <Box
                      component="form"
                      onSubmit={e => {
                        e.preventDefault();
                        Replenish(acc.id);
                      }}
                      sx={{ display: "flex", gap: 1, alignItems: "center" }}
                    >
                      <TextField
                        label="Сумма"
                        type="number"
                        variant="outlined"
                        value={amount}
                        onChange={e => setAmount(Number(e.target.value))}
                        disabled={replenishState === State.loading}
                        size="small"
                        sx={{ width: 120 }}
                      />
                      <Button
                        type="submit"
                        variant="contained"
                        color="success"
                        disabled={replenishState === State.loading || amount < 1}
                      >
                        OK
                      </Button>
                      <Button
                        variant="outlined"
                        color="inherit"
                        onClick={CloseReplenish}
                        disabled={replenishState === State.loading}
                      >
                        Отмена
                      </Button>
                      {replenishState === State.loading && <CircularProgress size={20} />}
                    </Box>
                    {replenishState === State.failure && (
                      <Typography color="error" sx={{ mt: 1 }}>
                        Ошибка пополнения. Попробуйте еще раз.
                      </Typography>
                    )}
                  </CardContent>
                </Collapse>
              </Card>
            </ListItem>
          ))}
        </List>
        {accounts.length === 0 && !loading && (
          <Typography variant="body1" color="text.secondary" align="center" sx={{ mt: 3 }}>
            Нет счетов.
          </Typography>
        )}
      </Collapse>
    </Box>
  );
};
