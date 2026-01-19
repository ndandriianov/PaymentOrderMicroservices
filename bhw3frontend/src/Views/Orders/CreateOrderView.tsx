import { State } from "../../Models/State.ts";
import React, { useState } from "react";
import {Box, Button, Card, CardContent, Collapse, IconButton, TextField, Typography,
  CircularProgress, Alert} from "@mui/material";
import ExpandLessIcon from "@mui/icons-material/ExpandLess";
import ExpandMoreIcon from "@mui/icons-material/ExpandMore";
import AddCircleIcon from "@mui/icons-material/AddCircle";
import RemoveCircleIcon from "@mui/icons-material/RemoveCircle";

interface CreateOrderViewProps {
  state: State;
  createOrder: (userId: number, amount: number, description: string | null) => Promise<void>;
  userId: string;
  setUserId: (id: string) => void;
  amount: string;
  setAmount: (amount: string) => void;
  description: string;
  setDescription: (description: string) => void;
}

const CreateOrderView = ({state, createOrder, userId, setUserId, amount, setAmount,
                           description, setDescription}: CreateOrderViewProps) => {
  const [collapsed, setCollapsed] = useState(false);

  const handleCreateOrder = (e: React.FormEvent) => {
    e.preventDefault();

    if (!userId || !amount) return;
    createOrder(Number(userId), Number(amount), description || null);
  };

  return (
    <Card sx={{ maxWidth: 500, margin: "32px auto", p: 2, boxShadow: 4 }}>
      <Box
        sx={{
          display: "flex",
          alignItems: "center",
          cursor: "pointer",
          mb: 1
        }}
        onClick={() => setCollapsed((v) => !v)}
      >
        {collapsed && <AddCircleIcon color="primary" sx={{ mr: 1 }} />}
        {collapsed || <RemoveCircleIcon color="primary" sx={{ mr: 1 }} />}
        <Typography variant="h5" sx={{ flexGrow: 1, userSelect: "none" }}>
          Создать заказ
        </Typography>
        <IconButton>
          {collapsed ? <ExpandMoreIcon /> : <ExpandLessIcon />}
        </IconButton>
      </Box>
      <Collapse in={!collapsed}>
        <CardContent sx={{ pt: 0 }}>
          <Box
            component="form"
            onSubmit={handleCreateOrder}
            sx={{ display: "flex", flexDirection: "column", gap: 2 }}
          >
            <TextField
              label="Id счета для оплаты"
              type="number"
              value={userId}
              onChange={e => setUserId(e.target.value.replace(/^0+/, ""))}
              fullWidth
              disabled={state === State.loading}
              inputProps={{ min: 0 }}
              required
              InputLabelProps={{ shrink: true }}
            />
            <TextField
              label="Цена"
              type="number"
              value={amount}
              onChange={e => setAmount(e.target.value.replace(/^0+/, ""))}
              fullWidth
              disabled={state === State.loading}
              inputProps={{ min: 0 }}
              required
              InputLabelProps={{ shrink: true }}
            />
            <TextField
              label="Описание"
              value={description}
              onChange={e => setDescription(e.target.value)}
              fullWidth
              multiline
              minRows={2}
              disabled={state === State.loading}
              sx={{ mb: 1 }}
              InputLabelProps={{ shrink: true }}
            />
            <Button
              type="submit"
              variant="contained"
              disabled={state === State.loading || !userId || !amount}
              size="large"
            >
              Создать заказ
              {state === State.loading && (
                <CircularProgress
                  size={20}
                  sx={{ ml: 2, color: "white" }}
                />
              )}
            </Button>
            {state === State.failure && (
              <Alert severity="error">Не удалось создать заказ</Alert>
            )}
            {state === State.success && (
              <Alert severity="success">Заказ создан</Alert>
            )}
          </Box>
        </CardContent>
      </Collapse>
    </Card>
  );
};

export default CreateOrderView;
