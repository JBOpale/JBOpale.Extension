# Contribuer à JBOpale.Extensions

Règles de travail du dépôt, versionnées ici car `CLAUDE.md` est exclu par `.gitignore`. Les règles de tests, de paquets vulnérables et de couverture sont rappelées en en-tête de `.github/workflows/pr-tests.yml`.

## Règle : tout développement part de `dev`, jamais de `main`

- Le dépôt JBOpale.Extension a deux branches permanentes : `dev` (intégration) et `main` (production, publication NuGet par tag). `dev` est la branche par défaut du dépôt.
- Toute branche de travail (`feature/…`, `fix/…`, `claude/…`) est créée depuis `dev` à jour (`git fetch origin dev && git checkout -b <branche> origin/dev`), jamais depuis `main`, et sa PR cible `dev`.
- `main` ne reçoit que des PR `dev` → `main`, sur validation explicite de Jérôme. Aucun commit ni aucune branche de travail ne part de `main` (seule exception : un correctif urgent de production, sur demande explicite, ensuite reporté dans `dev`).
- Si une session démarre sur `main` ou sur une branche qui n'est pas basée sur `dev`, elle se rebase/recrée sur `origin/dev` avant le premier commit.

## Règle : runners GitHub Actions mutualisés

- Les jobs de test partent sur le premier runner self-hosted libre du bon système, quelle que soit la machine (« maison » ou « bureau ») : `runs-on: [self-hosted, Windows, jbopale-pool]` (ou `[self-hosted, Linux, jbopale-pool]` pour un job Linux). L'étiquette `jbopale-pool` est posée sur les quatre runners.
- Exception : un job qui publie, signe ou déploie reste sur UNE machine désignée. Ici, le job « JBOpale.Extensions - Publication NuGet » de `publish.yml` reste sur `[self-hosted, Windows, SURFACE-BOOK-3]`.
- Jamais de runner hébergé `ubuntu-*` / `windows-*` pour exécuter du travail (facturation GitHub bloquée). Seule occurrence : `pr-tests.yml` envoie les PR venant d'un fork sur `ubuntu-latest`, où le job échoue dès la première étape, pour que leur code ne s'exécute jamais sur un runner self-hosted.
- Un job mutualisé ne doit dépendre d'aucun chemin en dur, d'aucune donnée locale ni d'aucun outil propre à une machine. Prérequis de chaque runner Windows du pool : PowerShell 7 (`pwsh`), Git, outils de compilation .NET Framework 4.8 (Developer Pack / pack de ciblage), accès à nuget.org et au téléchargement des SDK .NET 8 et 10 (installés par `actions/setup-dotnet`).
- Ne jamais renommer un job : les rulesets exigent le check « JBOpale.Extensions - Tests PR ».
