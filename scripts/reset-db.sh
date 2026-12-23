#!/usr/bin/env bash
set -euo pipefail

# Resets the SQLite database so synthetic seed data is cleanly recreated on next startup.
# Usage:
#   ./scripts/reset-db.sh           # Reset local SQLite files under data/
#   ./scripts/reset-db.sh --docker  # Stop Docker Compose, remove named volume, and restart

if [[ "${1:-}" == "--docker" ]]; then
  echo "Stopping containers and removing named SQLite volume..."
  docker compose down -v
  echo "Rebuilding and starting containers to re-seed synthetic data..."
  docker compose up -d --build
  echo "Done. Verify health with: curl -f http://localhost:8080/health"
  exit 0
fi

echo "Removing local SQLite database files..."
rm -f data/realestate.db data/realestate.db-shm data/realestate.db-wal
rm -f src/RealEstate.Api/data/realestate.db src/RealEstate.Api/data/realestate.db-shm src/RealEstate.Api/data/realestate.db-wal
echo "Local SQLite database files removed. Start the API ('dotnet run --project src/RealEstate.Api') to recreate and re-seed."
