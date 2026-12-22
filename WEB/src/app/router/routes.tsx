import { createBrowserRouter } from "react-router";
import App from "../App";
import NotFound from "../../features/errors/NotFound";
import ErrorPage from "../../features/errors/ErrorPage";
import RequestLoginForm from "../../features/auth/RequestLoginForm";


export const routes = createBrowserRouter([
  {
    path: "/",
    element: <App />,
    errorElement: <ErrorPage />,
    children: [
      { path: "login", element: <RequestLoginForm /> },

      { path: "*", element: <NotFound /> },
    ],
  },
]);
