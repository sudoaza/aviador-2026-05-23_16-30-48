# Preferences

## Git

- Commits and pushes go to the `sudoaza/aviador` GitHub repository.
- Keep the **local** git config (this repo only) anonymous:
  - `user.name = user`
  - `user.email = user@example.org`
- Never set or modify the **global** git config. Only use `git config --local`.
- Verify before first commit: `git config --local user.name && git config --local user.email`.

```bash
# ✅ GOOD — local-only, anonymous
git config --local user.name "user"
git config --local user.email "user@example.org"

# ❌ BAD — touches global identity
git config --global user.email "me@company.com"
```