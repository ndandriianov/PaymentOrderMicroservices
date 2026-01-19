import {type FC, useState} from "react";
import {Box, Card, Chip, CircularProgress, Collapse, Divider,
  IconButton, List, ListItem, Snackbar, Typography} from "@mui/material";
import RefreshIcon from "@mui/icons-material/Refresh";
import ExpandLessIcon from "@mui/icons-material/ExpandLess";
import ExpandMoreIcon from "@mui/icons-material/ExpandMore";
import CloseIcon from "@mui/icons-material/Close";
import {MapOrderStatus, type Order, OrderStatus} from "../../Models/Orders.ts";
import AddCircleIcon from "@mui/icons-material/AddCircle";
import RemoveCircleIcon from "@mui/icons-material/RemoveCircle";

function getStatusColor(status: OrderStatus) {
  switch (status) {
    case OrderStatus.New:
      return "info";
    case OrderStatus.Finished:
      return "success";
    case OrderStatus.Cancelled:
      return "error";
    default:
      return "default";
  }
}

interface OrdersViewProps {
  orders: Order[];
  loading: boolean;
  error: string | null;
  onRefresh: () => void;
}

const OrdersView: FC<OrdersViewProps> = ({orders, loading, error, onRefresh,}) => {
  const [collapsed, setCollapsed] = useState(false);

  return (
    <Box sx={{ maxWidth: 700, margin: "32px auto" }}>
      <Box sx={{ display: "flex", alignItems: "center", mb: 2, cursor: "pointer" }}>
        {collapsed && <AddCircleIcon color="primary" sx={{ mr: 1 }} />}
        {collapsed || <RemoveCircleIcon color="primary" sx={{ mr: 1 }} />}
        <Typography
          variant="h4"
          sx={{ flexGrow: 1, userSelect: "none" }}
          onClick={() => setCollapsed((v) => !v)}
        >
          Заказы
        </Typography>
        <IconButton onClick={() => setCollapsed((v) => !v)}>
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
          <IconButton size="small" color="inherit">
            <CloseIcon fontSize="small" />
          </IconButton>
        }
      />

      <Collapse in={!collapsed}>
        <List>
          {orders.map((order) => (
            <ListItem key={order.id} disableGutters sx={{ mb: 2 }}>
              <Card
                sx={{
                  width: "100%",
                  p: 2,
                  boxShadow: 3,
                  borderRadius: 3,
                  bgcolor: "#f9f9fb",
                  border: "1px solid #eee",
                  "&:hover": { boxShadow: 8, borderColor: "#c5cae9" },
                }}
              >
                <Box sx={{ display: "flex", alignItems: "center", mb: 1 }}>
                  <Typography variant="h6" sx={{ mr: 2 }}>
                    № {order.id}
                  </Typography>
                  <Chip
                    label={MapOrderStatus(order.status)}
                    color={getStatusColor(order.status) as any}
                    size="small"
                    sx={{ fontWeight: 500, fontSize: 15, ml: "auto" }}
                  />
                </Box>
                <Divider sx={{ mb: 1 }} />
                <Box sx={{ display: "flex", gap: 2, mb: 1 }}>
                  <Typography variant="body2" color="text.secondary">
                    <b>Заказчик:</b> {order.userId}
                  </Typography>
                  <Typography variant="body2" color="text.secondary">
                    <b>Сумма:</b> <span style={{ fontWeight: 600 }}>{order.amount}</span>
                  </Typography>
                </Box>
                {order.description && (
                  <Box sx={{ mt: 1 }}>
                    <Typography
                      variant="body2"
                      sx={{
                        color: "#616161",
                        fontStyle: "italic",
                        background: "#f2f2f7",
                        px: 2,
                        py: 1,
                        borderRadius: 2,
                        fontSize: 15,
                      }}
                    >
                      {order.description}
                    </Typography>
                  </Box>
                )}
              </Card>
            </ListItem>
          ))}
        </List>
        {orders.length === 0 && !loading && (
          <Typography variant="body1" color="text.secondary" align="center" sx={{ mt: 3 }}>
            Нет заказов.
          </Typography>
        )}
      </Collapse>
    </Box>
  );
};

export default OrdersView;
