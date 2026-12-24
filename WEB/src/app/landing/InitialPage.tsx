import { Box, Button, Container, Stack, Typography } from "@mui/material";
import { Link } from "react-router";

const LOGO_SRC = "/public/logo_no_bg.png";

export default function InitialPage() {
  return (
    <Container maxWidth="md">
      <Stack
        component="section"
        aria-labelledby="hero-title"
        direction={{ xs: "column-reverse", md: "row" }}
        spacing={{ xs: 3, md: 6 }}
        sx={{ alignItems: "center" }}
      >
        <Stack
          spacing={{ xs: 2, md: 3 }}
          sx={{
            flex: 1,
            width: "100%",
            alignItems: { xs: "center", md: "flex-start" },
            textAlign: { xs: "center", md: "start" },
          }}
        >
          <Typography
            variant="overline"
            color="primary"
            sx={{ letterSpacing: 2, lineHeight: 1.6 }}
          >
            Software Engineer
          </Typography>

          <Typography
            id="hero-title"
            variant="h2"
            component="h1"
            sx={{
              fontWeight: 800,
              fontSize: { xs: "2.25rem", sm: "3rem", md: "3.75rem" },
              lineHeight: 1.1,
            }}
          >
            Ahmad Abdullah
          </Typography>

          <Typography
            variant="h6"
            component="p"
            color="text.secondary"
            sx={{
              maxWidth: 580,
              fontWeight: 400,
              fontSize: { xs: "1rem", sm: "1.25rem" },
            }}
          >
            I build software for smart agriculture.
          </Typography>

          <Button
            variant="contained"
            size="large"
            component={Link}
            to="/contact"
            sx={{
              width: { xs: "100%", sm: "auto" },
              maxWidth: { xs: 360, sm: "none" },
            }}
          >
            Contact me
          </Button>
        </Stack>

        <Box
          component="img"
          src={LOGO_SRC}
          alt="Ahmad Abdullah personal brand logo"
          fetchPriority="high"
          sx={{
            display: "block",
            objectFit: "contain",
            flexShrink: 0,
            width: { xs: 140, sm: 180, md: 240 },
            height: { xs: 140, sm: 180, md: 240 },
          }}
        />
      </Stack>
    </Container>
  );
}
