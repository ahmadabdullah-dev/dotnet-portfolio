import { createBrowserRouter } from "react-router";
import App from "../App";
import NotFound from "../../features/errors/NotFound";
import ErrorPage from "../../features/errors/ErrorPage";
import RequestLoginForm from "../../features/auth/RequestLoginForm";
import CreateContact from "../../features/contact/CreateContact";
import LandingPage from "../landing/LandingPage";
import AdminDashboard from "../../features/admin/AdminDashboard";
import RequireAdminRole from "./RequireAdminRole";
import RequireAuth from "./RequireAuth";
import AllBlogs from "../../features/blogs/AllBlogs";
import BlogDetails from "../../features/blogs/BlogDetails";


export const routes = createBrowserRouter([
  {
    path: "/",
    element: <App />,
    errorElement: <ErrorPage />,
    children: [
      { index: true, element: <LandingPage /> },
      { path: "blogs", element: <AllBlogs /> },
      { path: "blog/:slug", element: <BlogDetails /> },
      { path: "login", element: <RequestLoginForm /> },
      { path: "contact", element: <CreateContact /> },
      { path: "admin", element: <AdminDashboard /> },
      {
        element: <RequireAuth />,
        children: [
          {
            element: <RequireAdminRole />,
            children: [{ path: "admin", element: <AdminDashboard /> }],
          },
        ],
      },
      { path: "*", element: <NotFound /> },
    ],
  },
]);
