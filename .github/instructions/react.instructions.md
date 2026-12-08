---
applyTo: "loans-ui/**"
---
- TypeScript strict; no `any`.
- React only displays API data; never re-implement allocation in the UI.
- Missing balance renders blank; 0 renders "0".
- Handle loading and error states explicitly; call the API via /api (Vite proxy).
- Use functional components and hooks; avoid class components.
- Keep components small and focused; prefer composition over inheritance.
- Use context and custom hooks for shared state and logic; avoid prop drilling.