import React from 'react';
import { BrowserRouter as Router, Routes, Route, useLocation } from 'react-router-dom';
import { Toaster } from 'react-hot-toast';
import 'bootstrap/dist/css/bootstrap.min.css';

// import './App.css';
import Navbar from './shared/layout/Navbar/Navbar';
import Footer from './shared/layout/Footer/Footer';

// Import pages
import HomePage from './features/Home';
import AboutPage from './features/About/About';
import ContactPage from './features/Contact/Contact';
import ProductDetailPage from './features/ProductDetail';
import AccountPage from './features/Account/AccountPage';
import AccountRegisterPage from './features/Account/AccountRegisterPage';
import CartPage from './features/Cart/CartPage';
import OrdersPage from './features/Order/orders';
import WishlistPage from './features/Wishlist/WishlistPage';
import OrderHistoryPage from './features/Order/OrderHistory';

import GenericCollectionPage from './features/Departments/shared/GenericCollectionPage';

import {
  SuperAdminDashboard,
  SuperAdminLogin,
  ADMIN_LOGIN_PATH,
  ADMIN_DASHBOARD_PATH,
  isAdminRoute,
} from './features/Admin';

const collectionRoutes = [
  { path: 'FeaturedCollection', id: 'featured', title: 'Featured Collections' },
  { path: 'FreshCollection', id: 'fresh', title: 'Fresh Collections' },
  { path: 'GroceryCollection', id: 'grocery', title: 'Grocery Collections' },
  { path: 'JewelryCollection', id: 'jewelry', title: 'Jewelry Collections' },
  { path: 'StationeryCollection', id: 'stationery', title: 'Stationery Collections' },
  { path: 'KidsCollection', id: 'kids', title: 'Kids Collections' },
  { path: 'PetsCollection', id: 'pets', title: 'Pets Collections' },
  { path: 'MenCollection', id: 'men', title: 'Men Collections' },
  { path: 'HomeCollection', id: 'home', title: 'Home Collections' },
  { path: 'WomenCollection', id: 'women', title: 'Women Collections' },
  { path: 'BeautyCollection', id: 'beauty', title: 'Beauty Collections' },
];

const AppRoutes = () => {
  const location = useLocation();
  const hideCommerceChrome = isAdminRoute(location.pathname);

  return (
    <div className="App">
      {!hideCommerceChrome && <Navbar />}
      <Routes>
        <Route path="/" element={<HomePage />} />
        <Route path="/about" element={<AboutPage />} />
        <Route path="/contact" element={<ContactPage />} />

        <Route path="/account" element={<AccountPage />} />
        <Route path="/account/register" element={<AccountRegisterPage />} />
        <Route path="/cart" element={<CartPage />} />
        <Route path="/orders" element={<OrdersPage />} />
        <Route path="/orders/history" element={<OrderHistoryPage />} />
        <Route path="/wishlist" element={<WishlistPage />} />

        {/* Product Detail Route */}
        <Route path="/product/:id" element={<ProductDetailPage />} />

        {/* Collection Routes */}
        {collectionRoutes.map((col) => (
          <React.Fragment key={col.id}>
            <Route
              path={`/${col.path}`}
              element={<GenericCollectionPage collectionId={col.id} title={col.title} />}
            />
            <Route
              path={`/${col.path}/:id`}
              element={<ProductDetailPage />}
            />
          </React.Fragment>
        ))}

        {/* Super admin routes */}
        <Route path={ADMIN_LOGIN_PATH} element={<SuperAdminLogin />} />
        <Route path={ADMIN_DASHBOARD_PATH} element={<SuperAdminDashboard />} />
      </Routes>
      {!hideCommerceChrome && <Footer />}
      {!hideCommerceChrome && <WishlistPage />}
    </div>
  );
};

function App() {
  return (
    <Router>
      <Toaster 
        position="top-right"
        toastOptions={{
          duration: 3000,
          style: {
            background: '#333',
            color: '#fff',
          },
          success: {
            style: {
              background: '#425c4b',
            },
          },
          error: {
            style: {
              background: '#c44',
            },
          },
        }}
      />
      <AppRoutes />
    </Router>
  );
}

export default App;
