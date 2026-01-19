import React, { useState } from "react";
import { State } from "../../Models/State.ts";
import {Box, Button, Card, CardContent, Collapse, IconButton, TextField, Typography, CircularProgress, Alert} from "@mui/material";
import AddCircleIcon from "@mui/icons-material/AddCircle";
import RemoveCircleIcon from "@mui/icons-material/RemoveCircle";
import ExpandLessIcon from "@mui/icons-material/ExpandLess";
import ExpandMoreIcon from "@mui/icons-material/ExpandMore";


interface CreateAccountViewProps {
  state: State;
  createAccount: (id: number) => Promise<void>;
}

const CreateAccountView = ({ state, createAccount }: CreateAccountViewProps) => {
  const [inputId, setInputId] = useState<string>("");
  const [collapsed, setCollapsed] = useState(false);

  const handleCreateAccount = (e: React.FormEvent) => {
    e.preventDefault();
    createAccount(Number(inputId));
  };

  return (
    <Card sx={{ maxWidth: 400, margin: "32px auto", p: 2, boxShadow: 4 }}>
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
          Создать счет
        </Typography>
        <IconButton>
          {collapsed ? <ExpandMoreIcon /> : <ExpandLessIcon />}
        </IconButton>
      </Box>

      <Collapse in={!collapsed}>
        <CardContent sx={{ pt: 0 }}>
          <Box
            component="form"
            onSubmit={handleCreateAccount}
            sx={{ display: "flex", flexDirection: "column", gap: 2 }}
          >
            <TextField
              label="Account ID"
              type="number"
              value={inputId}
              onChange={e => setInputId(e.target.value.replace(/^0+/, ""))}
              fullWidth
              disabled={state === State.loading}
              inputProps={{ min: 0 }}
              required
              sx={{ mt: "10px" }}
              InputLabelProps={{ shrink: true }}
            />
            <Button
              type="submit"
              variant="contained"
              disabled={state === State.loading}
              size="large"
            >
              Создать счет
              {state === State.loading && (
                <CircularProgress
                  size={20}
                  sx={{ ml: 2, color: "white" }}
                />
              )}
            </Button>

            {state === State.conflict && (
              <Alert severity="error">
                Счет с таким id уже существует!
              </Alert>
            )}
            {state === State.failure && (
              <Alert severity="error">
                Не удалось создать счет
              </Alert>
            )}
            {state === State.success && (
              <Alert severity="success">Счет создан</Alert>
            )}
          </Box>
        </CardContent>
      </Collapse>
    </Card>
  );
};

export default CreateAccountView;
