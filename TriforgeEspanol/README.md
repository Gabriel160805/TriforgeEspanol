# TriforgeEspanol

Mod de traducción al español para **Triforge** (*The Legend of Zelda: A Link to the Past*), desarrollado con base en el trabajo de **DSkywalk** en su repositorio [trazel](https://github.com/DSkywalk/trazel) (`scripts/zelda_s_bank1.txt`, `scripts/zelda_s_bank2.txt` y `ending/script_spa.txt`).

## Qué incluye

- **`Data/spanish.json`**: Los **396 diálogos** no vacíos del juego (IDs `MessageId` 1–396, dejando `Empty` = 0 vacío), convertidos a la notación exacta de Triforge y recargables en caliente mientras juegas.
- **`Data/menus_es.json`**: Traducción de los **menús propios de Triforge** (pausa, opciones y pestañas, etiquetas de ajustes, controles, logros, selector de pelo, mover HUD, mods, pantalla de carga, mapa de mazmorra, etc.) vía `engineTexts`, también editable en caliente.
- **`TriforgeEspanolMod.cs`**:
  - Genera automáticamente los glifos **`¡`** y **`¿`** rotando **180°** `!` y `?` de la fuente de la ROM del jugador (para que la curva de `¿` abra correctamente hacia la derecha, si esa ROM no los trae ya). Los acentos españoles (`á`, `é`, `í`, `ó`, `ú`, `ñ`, `ü`, mayúsculas, `:` y `;`) los genera Triforge automáticamente.
  - Corrige la colisión de la letra **`é`** (y otros caracteres `0x67–0x6F` como `ê`, `à`, `ù`, `ç`, `Ä`, `Ö`, `Ü`, `ä`) en la ROM europea en inglés (`en` / `eu`), donde Triforge confundía `é` con el comando `[NextPic]` (`0x67`) y la ocultaba en los diálogos.
  - Traduce las leyendas de las **16 escenas** de los créditos finales mediante `Game.Story.Credits.SetCaption(...)`.
- **`../convert_trazel.py`**: Script reproducible por si editas los archivos de `scripts/` y quieres regenerar `Data/spanish.json`.

## Requisitos para compilar y probar

1. **SDK de .NET 9** (https://dotnet.microsoft.com/download).
2. **Triforge** instalado y abierto al menos una vez con tu ROM ya agregada.

## Cómo compilar, probar y empaquetar

Desde esta carpeta (`TriforgeEspanol/`):

```powershell
# 1. Compilar (la primera vez indica dónde está Triforge.exe)
dotnet build -p:TriforgeGame="C:\ruta\a\Triforge"

# 2. Jugar con el mod y el panel de desarrollo
dotnet run

# 3. Generar el archivo .tfmod para compartir o instalar en el launcher
dotnet publish -p:PublishProfile=Triforge
```

El archivo `.tfmod` se creará en `TriforgeEspanol\.triforge\Packages\TriforgeEspanol-1.0.3.tfmod`.

> **Importante:** Nunca compartas la carpeta `.triforge/`, porque contiene una copia de tu juego/datos generados desde tu ROM.

## Editar diálogos en caliente

Puedes editar directamente `Data/spanish.json` (incluso mientras el juego está abierto en modo debug): Triforge detectará el cambio y recargará los textos al instante.

Si quieres corregir pequeñas erratas que venían en los scripts originales de Trazel, revisa por ejemplo:
- `cesped` → `césped`
- `Tieblas` → `Tinieblas`
- `heróica` → `heroica`
- `Adios` → `Adiós`
- `Holihan` → `Houlihan`
- `Si` / `si` / `se` (en algunos casos interrogativos o imperativos)

## Traducir también los menús propios de Triforge

Este mod traduce los diálogos y escenas del juego original. Los menús propios de Triforge (pausa, opciones, launcher, etc.) se traducen por separado con un archivo `es.po` (ver la guía *Translating Triforge* en la wiki oficial).

## Créditos y licencia

Desarrollado por **Gabriel160805** ([github.com/Gabriel160805](https://github.com/Gabriel160805)), tomando como base el trabajo de traducción de **DSkywalk** en [github.com/DSkywalk/trazel](https://github.com/DSkywalk/trazel) (**GPLv3**). Antes de publicar el `.tfmod` en el catálogo de Triforge, asegúrate de cumplir las reglas de atribución y licencia (incluir `CREDITS.txt` si corresponde) y elegir una licencia en `Package/package.json`.
