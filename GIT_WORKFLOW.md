# Git workflow for the lab

## Branches

1. `codex/setup-project` - создание WPF-проекта и реализация приложения.
2. `codex/report-template` - добавление шаблона отчета.
3. `codex/git-workflow` - описание структуры веток и команд для отчета.

## Recommended commands

Показать дерево истории:

```powershell
git log --graph --oneline --decorate --all
```

Показать список веток:

```powershell
git branch -a
```

Показать краткий статус:

```powershell
git status --short
```

## How to describe the process in the report

1. Создана отдельная ветка для основной реализации WPF-приложения.
2. После завершения основной разработки была создана ветка с шаблоном отчета.
3. Затем была создана ветка с описанием git-процесса и полезными командами.
4. Все ветки объединялись в основную ветку после завершения своих задач.
