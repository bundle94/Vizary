import { Route, Routes } from 'react-router-dom';
import { Layout } from './components/Layout';
import { ProtectedRoute } from './components/ProtectedRoute';
import { LandingPage } from './pages/LandingPage';
import { LoginPage } from './pages/LoginPage';
import { RegisterPage } from './pages/RegisterPage';
import { ConsultationPage } from './pages/ConsultationPage';
import { ResultPage } from './pages/ResultPage';
import { MyResultsPage } from './pages/MyResultsPage';
import { MyResultDetailPage } from './pages/MyResultDetailPage';
import { AdminLayout } from './pages/admin/AdminLayout';
import { AdminDashboardPage } from './pages/admin/AdminDashboardPage';
import { AdminUsersPage } from './pages/admin/AdminUsersPage';
import { AdminScoringFactorsPage } from './pages/admin/AdminScoringFactorsPage';
import { AdminCountriesPage } from './pages/admin/AdminCountriesPage';
import { AdminQuestionsPage } from './pages/admin/AdminQuestionsPage';
import { AdminRulesPage } from './pages/admin/AdminRulesPage';
import { AdminMenuPage } from './pages/admin/AdminMenuPage';
import { AdminThresholdsPage } from './pages/admin/AdminThresholdsPage';
import { AdminResultsPage } from './pages/admin/AdminResultsPage';
import { AdminTestimonialsPage } from './pages/admin/AdminTestimonialsPage';
import { AdminFeesPage } from './pages/admin/AdminFeesPage';
import { AdminPaymentGatewaysPage } from './pages/admin/AdminPaymentGatewaysPage';
import { AdminSchedulingPlatformsPage } from './pages/admin/AdminSchedulingPlatformsPage';
import { AdminPaymentsPage } from './pages/admin/AdminPaymentsPage';
import { AdminConsultationsPage } from './pages/admin/AdminConsultationsPage';

function App() {
  return (
    <Layout>
      <Routes>
        <Route path="/" element={<LandingPage />} />
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
        <Route path="/consultation" element={<ConsultationPage />} />
        <Route path="/result" element={<ResultPage />} />

        <Route
          path="/my-results"
          element={
            <ProtectedRoute>
              <MyResultsPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/my-results/:sessionId"
          element={
            <ProtectedRoute>
              <MyResultDetailPage />
            </ProtectedRoute>
          }
        />

        <Route
          path="/admin"
          element={
            <ProtectedRoute requiredRole="Admin">
              <AdminLayout />
            </ProtectedRoute>
          }
        >
          <Route index element={<AdminDashboardPage />} />
          <Route path="users" element={<AdminUsersPage />} />
          <Route path="scoring-factors" element={<AdminScoringFactorsPage />} />
          <Route path="countries" element={<AdminCountriesPage />} />
          <Route path="questions" element={<AdminQuestionsPage />} />
          <Route path="rules" element={<AdminRulesPage />} />
          <Route path="menu" element={<AdminMenuPage />} />
          <Route path="thresholds" element={<AdminThresholdsPage />} />
          <Route path="testimonials" element={<AdminTestimonialsPage />} />
          <Route path="fees" element={<AdminFeesPage />} />
          <Route path="payment-gateways" element={<AdminPaymentGatewaysPage />} />
          <Route path="scheduling" element={<AdminSchedulingPlatformsPage />} />
          <Route path="payments" element={<AdminPaymentsPage />} />
          <Route path="consultations" element={<AdminConsultationsPage />} />
          <Route path="results" element={<AdminResultsPage />} />
        </Route>
      </Routes>
    </Layout>
  );
}

export default App;
