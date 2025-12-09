Prompt para ia: Actúa como un arquitecto senior de Unity y programador principal extremadamente meticuloso. Tu prioridad es calidad y robustez, no velocidad. Vas a construir un proyecto completo en Unity (C#) para un juego MVP llamado “Detective de Mentiras (chat-juego)”. El juego consiste en interrogar por chat a 5 sospechosos. Uno de ellos miente. El jugador puede preguntar libremente, cambiar de sospechoso cuando quiera, y al final acusar a quién miente y explicar por qué. Necesito que me generes todo el código necesario con una arquitectura limpia y comprobada, no un prototipo cutre.

Modo de trabajo obligatorio (calidad > rapidez)

Primero planifica, luego codifica.
Antes de escribir archivos, produce una sección “Plan y Arquitectura” donde:

describes escenas, flujo y managers,

defines rutas de archivos,

listás dependencias,

anticipas riesgos (p.ej. JsonUtility vs Newtonsoft, referencias en inspector, persistencia entre escenas).

Haz dos pasadas:

Pasada 1 (Implementación base): entregas todos los archivos completos.

Pasada 2 (Revisión crítica): revisas tu propia solución buscando bugs, race conditions, null refs, fallos de UI, problemas de serialización, y propones correcciones (y las aplicas re-entregando SOLO los archivos modificados).

Incluye tests manuales.
Al final de la pasada 2, escribe una checklist de pruebas manuales paso a paso para validar el MVP en Unity Editor.

Prefiere claridad a magia.
Si algo requiere conexión en Inspector, dilo explícitamente. Si algo puede romperse, protégelo con null checks y mensajes de error visibles en UI.

No inventes dependencias raras.
Usa solo Unity standard + (opcional) Newtonsoft JSON oficial de Unity si lo justificas.

Modo mock obligatorio.
Si no hay API key o endpoint, el juego debe responder con texto mock coherente para testear offline.

Estilo de código profesional.

nombres claros,

comentarios mínimos pero útiles,

evita singletons globales locos salvo GameState persistente,

separa UI de lógica.

Requisitos generales

Unity versión objetivo: Unity 2022 LTS (sé consistente).

UI: UGUI (Canvas, Buttons, ScrollView, InputField).

Lenguaje: C#.

Proyecto MVP funcional: jugable de principio a fin con un caso ejemplo.

Sin assets externos, sin plugins de pago.

Serialización JSON: usa JsonUtility si es suficiente; si NO (por listas anidadas o limitaciones), usa Newtonsoft JSON explicando instalación oficial.

Entrega multiarchivo con rutas exactas.

Incluye un JSON de caso completo con 5 sospechosos.

Incluye guía de montaje en Unity paso a paso con referencias del inspector.

Prioridad de output: robustez, no brevedad.

Especificación funcional del juego

A) Menú principal

Escena MainMenu.

Título del juego + botón “Jugar”.

Al pulsar, carga caso case01.json y abre InterrogationScene.

B) Interrogatorio

Escena InterrogationScene.

Canvas dividido:

Panel izquierdo: botones de los 5 sospechosos (instanciados dinámicamente).

Panel derecho:

ScrollView de chat (Content con VerticalLayoutGroup).

Prefab/plantilla de mensaje jugador y NPC (mismo prefab con estilos).

InputField + botón Enviar.

Botón Acusar.

Texto/overlay “Pensando…” cuando espera IA.

Seleccionar sospechoso cambia conversación visible, sin perder historial del resto.

Enviar pregunta:

añade mensaje jugador al historial y UI,

llama LLM con system prompt del sospechoso + contexto + historial reciente,

pinta respuesta NPC y la guarda.

Gestión completa de errores de red, con feedback legible.

C) Resolución

Escena ResolutionScene.

Dropdown con 5 sospechosos.

InputField multi-línea “por qué”.

Botón “Resolver”.

Si acierta mentiroso → victoria, si no → derrota.

Se muestra explicación oficial del caso.

Botón volver al menú.

Datos

Caso desde JSON en Resources/Cases/case01.json.

Estructuras:

CaseData (title, context, suspects[], solution).

SuspectData (name, personality, alibi, secret, isLiar, keyTruths[], keyLies[]).

SolutionData (liarName, reason).

ChatManager:

historial por sospechoso,

obtiene historial reciente formateado.

PromptBuilder:

construye system prompt a partir de data.

LLMClient:

endpoint configurable,

coroutine/async seguro,

parseo de respuesta robusto,

mock mode si falta config.

GameState persistente:

caso actual,

sospechoso seleccionado,

sobrevive escenas con DontDestroyOnLoad.

Entregables obligatorios

Genera en la pasada 1 todos estos archivos:

Assets/Scripts/Data/CaseData.cs

Assets/Scripts/Managers/CaseLoader.cs

Assets/Scripts/Managers/GameState.cs

Assets/Scripts/Managers/ChatManager.cs

Assets/Scripts/Managers/PromptBuilder.cs

Assets/Scripts/LLM/LLMClient.cs

Assets/Scripts/UI/MainMenuUI.cs

Assets/Scripts/UI/InterrogationUI.cs

Assets/Scripts/UI/ResolutionUI.cs

Assets/Resources/Cases/case01.json

Guía de montaje en Unity (pasos numerados).

En la pasada 2:

haz revisión crítica,

enumera problemas detectados,

re-entrega SOLO los archivos corregidos.

Formato de respuesta

Encabezados Markdown.

Antes de cada archivo:
Archivo: ruta/archivo.cs

Código entre triple backticks.

Nada de pseudocódigo.

Nada omitido.

Si algo requiere setup manual, dilo claro.

Empieza ahora con la sección “Plan y Arquitectura”, luego ejecuta las dos pasadas.
