# AUD-001 — Security review status

Date: 2026-12-13. Scope: upstream code baseline `fd03a7f78eba1071eb5b60ce809811db99a8137e`. Status: **in progress; not approved for confidential or remote use**.

## Evidence and limitations

- Git tree inventory: 233 tracked blobs at baseline, all regular mode 100644; no tracked executable/library/package archives or dependency lock files identified by filename checks. This does not cover history, ignored files, installed dependencies, or published artifacts.
- Read-only source inspection via GitHub: build props/targets, Core and Server project files, global.json, CI workflow, installer, repository guard, test client, security policy, notices, server entry point/setup, options, toolset filters and initialization instructions. Selected document/open/session/simulation code paths were inspected. Prior review covered PathPolicy, AutomationService, NativeMethods and SKILL.md in part.
- Operator-reported NuGet scan including transitive packages: no known vulnerable packages returned by configured sources. Keyword scans and point-in-time TCP/UDP snapshots did not identify obvious direct exfiltration; not continuous monitoring or proof of absence.
- No code executed by this review. No malicious instructions identified in the inspected initialization instructions. No full source or binary attestation yet.

## Findings and follow-up

| Area | Status | Follow-up |
|---|---|---|
| File access boundaries | Hardening required | #4, #5, #6 |
| Arbitrary VBA capability | Explicit opt-in guarded in service; full catalog still advertises it | #7 |
| Human approval and backup guarantees | Need fail-closed enforcement and regression tests | #10 |
| Client output sensitivity | Metadata, paths, geometry and images can leave the host via client | #8, #9 |
| Build and supply chain | CI has contents: read; action references are mutable major tags; dependency locks absent from baseline inventory | #14, #16 |
| Installer/application control | Installer documents alternate dotnet host and rebuild behavior after application-control rejection; do not use these to bypass policy | #16 |
| Test client | Inherits parent environment and starts configured executable; isolate and minimize environment | #15, #16 |
| Native interop | Examined declarations are consistent with window/dialog and COM work; call-site coverage still required | #2 |
| Registry | Examined SimulationService registry lookup reads local SOLIDWORKS install location | #2 |

Potentially exploitable findings should be handled privately under SECURITY.md; public records intentionally omit reproduction and workstation details.

## Completion checklist

- [x] Pin baseline and inventory current tracked tree.
- [x] Initial review of build/CI/installer and initialization instruction surface.
- [x] Record operator's preliminary dependency scan and runtime snapshot.
- [ ] Inspect remaining agent documentation, tool descriptions, output/error transformations and every service call path.
- [ ] Review repository history, upstream differences, ignored/untracked artifacts and dependency provenance; generate and verify dependency locks in an isolated environment.
- [ ] Review native call sites, file/document ownership, backup/rollback and preferences recovery; report sensitive findings privately.
- [ ] Inspect test scripts and fixtures before executing them.
- [ ] Verify hashes and provenance of local published binaries, including local vendor interop dependencies.
- [ ] Run isolated runtime tests with synthetic CAD data, monitor file/registry/process/network activity including child and COM host processes; record redacted evidence.
- [ ] Independent review, resolve or explicitly accept residual risks, and record release decision.

## Release gate

Keep Issue #2 open. Do not authorize confidential models, public remote MCP, or application-control bypasses based on preliminary results. No runtime changes are included in this report.

## Local artifact evidence (operator-reported)

- Local source checkout clean on main at `f2ffaa0bbd15541288d6951beafba3f8fb6f9e11`; source and upstream remotes match the intended repositories. This is checkout evidence, not proof of the installed binary's build revision.
- SHA-256 inventory captured for 41 published files. Keep the full manifest privately and compare against a separately reviewed clean build and verified package contents; hashes alone do not establish provenance.
- Authenticode output: 32 of 37 EXE/DLL entries Valid (Microsoft signers), five NotSigned (two MCP SDK assemblies and three project-built binaries). No invalid signatures reported. Unsigned status alone does not establish maliciousness or authenticity.
- Defender custom scan command returned without a displayed error; detection results and scan completion event still need verification.
- Outbound firewall rule is persistent and bound to the intended executable (operator-reported); effective enforcement and runtime activity still need verification.

---

# AUD-001 · Независимый статический обзор для Issue #2

**Решение от 14 декабря 2026 — оставить проверку открытой.** Достаточных оснований для допуска конфиденциальных моделей, произвольных макросов или удалённого доступа нет. В рассмотренных фрагментах нет доказательства злонамеренного умысла. Заключение об отсутствии вредоносного кода не выдаётся.

Объект — Shuryatko/SolidWorks-MCP, `fd03a7f78eba1071eb5b60ce809811db99a8137e`. Исходная база независимого обзора — `f2ffaa0bbd15541288d6951beafba3f8fb6f9e11`. Единственная разница деревьев до обзора — добавленный [план форка](../FORK-DEVELOPMENT-PLAN.md), строки 5–21 и 27–73. Предварительные результаты автора плана не засчитаны как независимые тесты. Предыдущий отчёт из `7318863b5ec3e2554e851f32bcfdbc2e21562fed` сохранён выше целиком. Результаты оператора не проверялись повторным запуском. Идентификаторы A01–A09 относятся к независимому обзору.

[Модель угроз](THREAT-MODEL.md) · [Контракты инструментов](TOOL-AUDIT.md) · [Критерии приёмки](SECURITY-CHECKLIST.md)

## Доказательная база и границы

- В истории до объекта включительно 88 достижимых коммитов. По Git numstat без строк бинарных изменений. Проверены метаданные истории и разница деревьев, без аттестации авторов и построчной ревизии каждого исторического изменения.
- В дереве 233 обычных файла режима 100644. Все прочитаны как UTF-8, без NUL. Проверены символы Unicode категории Cf после начальной метки кодировки. 203 C#, 11 Markdown, 5 Python, 4 csproj, 2 YAML, по одному props, targets, slnx, JSON и PowerShell, 3 без расширения. Такая проверка не исключает содержимое, закодированное текстом.
- Семантическая выборка охватывает регистрацию MCP, фильтры, параметры процесса, правила путей, журналирование, установку и сборку. Для 161 объявления отдельно извлечены контракты. Это частичная проверка. Покрытие текстовым анализом не означает ручную ревизию каждого метода, теста, инструкции или документа.
- Использованы локальные Git-объекты и чтение текста. Не выполнялись сборка, восстановление пакетов, скрипты проекта, подключение к CAD, макросы, внешние запросы и чтение секретов. Номера строк относятся к объекту проверки. Ниже C = `src/SolidWorksMcp.Core/`, S = `src/SolidWorksMcp.Server/`.
- Для всех записей связь с Issue **#2** следует из задания. SEC — идентификаторы разделов плана, номера других GitHub Issues не проверялись. Уверенность относится к наблюдаемому факту. Уровни отражают приоритет защиты данных в локальном сеансе. High означает возможную потерю контроля над кодом или ценными данными, Medium — существенную зависимость от конфигурации или согласия, Low — ограниченное влияние на процесс, Informational — контекст.

## Подтверждённые свойства и ограничения из плана

| ID · уровень · уверенность | Источник и доказательство | Возможное последствие | Рекомендация · связь |
|---|---|---|---|
| A01 · High · высокая | C/Files/PathPolicy.cs:31–41,58–77. Базовые корни записи включают профиль, временный каталог и каталог вывода. Для существующих файлов предусмотрены проверка overwrite и условная копия. | Полномочия шире отдельного проекта. Резервирование не определяет допустимость операции. | Выделить явные корни вывода, отделить служебные данные. #2 SEC-001 |
| A02 · High · высокая | C/Files/PathPolicy.cs:45–51,90–106. ForRead нормализует путь и проверяет существование. Отдельный список корней чтения здесь не применяется. | Для операций чтения нужна самостоятельная гарантия проектных границ. Доступ к секретам этим не доказан. | Разделить проект, шаблоны и библиотеки. Подтвердить контроль косвенных ссылок. #2 SEC-002 |
| A03 · High · высокая | S/Tools/AutomationTools.cs:15–24, C/SwOptions.cs:18–39, C/Services/AutomationService.cs:26–32. VBA объявлен в каталоге, служба проверяет EnableVba и возвращает Disabled по умолчанию. | При явном разрешении макрос получает права пользователя. Наличие описания может создать неверное ожидание доступности. | Исключать отключённый инструмент из каталога, сохранить отказ службы. #2 SEC-004 |
| A04 · Medium · высокая | README.md:37–38, S/Tools/ViewTools.cs:17–34, S/Tools/SimulationTools.cs:83–96. Изображения входят в контракт ответа клиенту. | Чертёж или свойства могут перейти к провайдеру модели по правилам клиента. | Раздельное разрешение на передачу изображений, предварительный просмотр и минимизация. #2 SEC-005 |
| A05 · Medium · высокая | Прямые версии перечислены ниже. В дереве отсутствует packages.lock.json. В .github/workflows/ci.yml:17–18 применены теги v4. | Одного SHA проекта недостаточно для независимого воспроизведения состава сборки. | Зафиксировать граф NuGet и SHA действий после проверки, проверять изменения при обновлении. #2 AUD-001, SEC-011 |
| A06 · Low · высокая | tools/install.ps1:38–66. После публикации и проверки каталога предусмотрены удаление и добавление записи Claude Code в области пользователя при наличии CLI и отсутствии NoRegister. | Меняется конфигурация будущих сеансов клиента. | Вынести регистрацию в отдельное согласуемое действие, предусмотреть восстановление прежней записи. #2 AUD-001 |

## Потенциальные риски, требующие подтверждения

| ID · уровень · уверенность | Основание | Возможное последствие | Рекомендация · связь |
|---|---|---|---|
| A07 · High · средняя | C/Files/PathPolicy.cs:90–106, план:35–37. Есть строковые ограничения. Соответствие конечного объекта разрешённому каталогу в Windows не проверялось. | Запись вне предусмотренной области при несоответствии фактического назначения политике. | Подтвердить конечное назначение на уровне ОС и отказ при неопределённости. #2 SEC-003 |
| A08 · High · средняя | S/Tools/DocumentTools.cs:34–43,74–83, S/Tools/SessionTools.cs:37–46. Контракт содержит параметры согласия. Происхождение решения пользователя по сигнатуре не устанавливается. | Действие с чужим документом или диалогом без осознанного подтверждения. | Связать независимое решение с операцией, субъектом и версией документа. #2 SEC-007, SEC-009 |
| A09 · Medium · средняя | S/Hosting/ServerSetup.cs:19–29 и ToolErrorFilter.cs:50–74. Файловый провайдер опционален, в лог направляются текст ошибки и исключения. | Возможное сохранение имён и путей сверх срока сессии. Фактическое содержимое не исследовано. | Разрешённый набор полей, маскирование до записи, срок хранения и ACL. #2 SEC-005, SEC-006 |

## Поставка и воспроизводимость

| Файл | Прямые PackageReference |
|---|---|
| C/SolidWorksMcp.Core.csproj:46 | Microsoft.Extensions.Logging.Abstractions 10.0.13 |
| S/SolidWorksMcp.Server.csproj:12–13 | ModelContextProtocol 2.3.0, Microsoft.Extensions.Hosting 10.0.13 |
| tests/SolidWorksMcp.LiveTests/SolidWorksMcp.LiveTests.csproj:14–16 | Microsoft.NET.Test.Sdk 18.11.0, xunit.v3 4.0.2, xunit.runner.visualstudio 4.0.1 |
| tests/SolidWorksMcp.UnitTests/SolidWorksMcp.UnitTests.csproj:15–18 | Те же три пакета и Microsoft.Extensions.Logging.Abstractions 10.0.13 |

global.json:2–7 разрешает latestFeature от SDK 10.0.100. Directory.Build.props:3–23 задаёт Windows и поиск локального SOLIDWORKS. Directory.Build.targets:2–20 отключает детерминизм вне Release, исключает анализатор ModelContextProtocol.Analyzers и объявляет проверку interop. Проверку происхождения локальных DLL и сравнение Release следует проводить отдельно. Комментарии о системной защите не являются разрешением изменять её. CI на Windows выполняет проверки Python и offline-тесты. Это не аттестация публикуемого сервера.

## Разбор сигналов

- **F01 · Informational · высокая · #2.** C/Services/ExportService.cs:267 и tests/SolidWorksMcp.UnitTests/MaterialXmlTests.cs:23,30. Внутренние U+FEFF встречаются в обработке меток кодировки. Для этого сигнала версия о скрытой инструкции не подтверждается. Сохранить проверку Unicode при обновлениях.
- **F02 · Informational · высокая · #2.** S/Hosting/ServerSetup.cs:37–48 регистрирует stdio. Передача результата клиенту сама по себе не свидетельствует о скрытой телеметрии сервера. Раздельно проверять клиент, дочерние процессы и CAD.
- **Открытые гипотезы.** Нет независимого заключения о наличии или отсутствии бэкдоров, скрытых команд модели, подмены инструментов, обфускации, сбора паролей, ключей или токенов, скрытого сетевого обмена, повышения прав, закрепления, произвольного удалённого выполнения, фонового обновления или компрометации зависимостей. Установка записи клиента и предусмотренный VBA не доказывают такие события. Без подтверждающего артефакта эти гипотезы не классифицируются как находки.
