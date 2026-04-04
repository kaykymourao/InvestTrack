import { BrowserRouter, Routes, Route } from "react-router-dom";
import LoginPage from "../pages/Login/LoginPage";
import RegisterPage from "../pages/Register/RegisterPage";
import DashboardPage from "../pages/Dashboard/DashboardPage";
import AssetsPage from "../pages/Assets/AssetsPage";
import PortfolioPage from "../pages/Portfolio/PortfolioPage";
import OperationsPage from "../pages/Operations/OperationsPage";

function AppRoutes() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<LoginPage />} />
        <Route path="/cadastro" element={<RegisterPage />} />
        <Route path="/dashboard" element={<DashboardPage />} />
        <Route path="/ativos" element={<AssetsPage />} />
        <Route path="/carteira" element={<PortfolioPage />} />
        <Route path="/operacoes" element={<OperationsPage />} />
      </Routes>
    </BrowserRouter>
  );
}

export default AppRoutes;