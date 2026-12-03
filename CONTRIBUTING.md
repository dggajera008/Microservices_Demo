# Contributing

## Feature branch and pull request workflow

Make changes on a feature branch and merge them into `main` through a pull
request. Do not commit or push changes directly to `main`.

In JetBrains:

1. Update your local `main` branch from `origin/main`.
2. Use **Git > Branches > New Branch** to create and check out a branch from
   `main`. Use the name `feature/<short-description>`.
3. Commit your changes while that feature branch is checked out. Commits are
   recorded on the current branch.
4. Push the feature branch to `origin` and open a pull request with `main` as
   the base branch.
5. Request a review. Merge only after at least one approval.

After the pull request is merged, update local `main` before creating the next
feature branch.

The one-approval requirement is the intended review policy. GitHub branch
protection must also be enabled for `main` to enforce it and prevent direct
pushes.
