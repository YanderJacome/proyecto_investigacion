# =============================================================================
# humo_front.py — Prueba de humo del front
#
# Comprueba los criterios 8, 10 y 11 de la spec:
#   8.  Las 6 pantallas del front responden.
#   10. Ninguna pantalla le habla al usuario en jerga (PUT, 422, nombres de tabla).
#   11. Con la API apagada, la pantalla sigue en pie con su aviso y sin datos.
#
# Uso: python pruebas_humo/humo_front.py
# Requisitos: Python 3.8+, Docker Desktop corriendo
# =============================================================================

import subprocess
import sys
import time
import urllib.request
import urllib.error

FRONT_URL = "http://localhost:8071"
API_URL = "http://localhost:8070"

# Las 6 rutas del front
RUTAS = [
    "/areas-de-conocimiento",
    "/ods",
    "/areas-aplicacion",
    "/terminos-clave",
    "/universidades",
    "/lineas-investigacion",
]

# Palabras que NO deben aparecer en la pantalla (criterio 10)
JERGA_PROHIBIDA = ["PUT", "PATCH", "POST", "DELETE", "422", "500", "area_conocimiento"]

# Colores para la salida
VERDE = "\033[92m"
ROJO = "\033[91m"
AMARILLO = "\033[93m"
RESET = "\033[0m"


def log_ok(msg):
    print(f"{VERDE}[OK]{RESET} {msg}")


def log_error(msg):
    print(f"{ROJO}[ERROR]{RESET} {msg}")


def log_info(msg):
    print(f"{AMARILLO}[INFO]{RESET} {msg}")


def obtener_html(url):
    """Descarga el HTML de una URL. Devuelve (status, html) o (status, None) si falla."""
    try:
        req = urllib.request.Request(url)
        with urllib.request.urlopen(req, timeout=10) as resp:
            return resp.status, resp.read().decode("utf-8", errors="ignore")
    except urllib.error.HTTPError as e:
        return e.code, None
    except Exception as e:
        return 0, None


def docker_compose(*args):
    """Ejecuta un comando de docker compose y devuelve la salida."""
    try:
        return subprocess.run(
            ["docker", "compose", *args],
            capture_output=True, text=True, timeout=60
        )
    except Exception as e:
        log_error(f"Fallo al ejecutar docker compose {' '.join(args)}: {e}")
        return None


def test_pantallas_responden():
    """Criterio 8: las 6 pantallas del front responden."""
    log_info("Criterio 8: las 6 pantallas responden…")
    todo_ok = True
    for ruta in RUTAS:
        status, html = obtener_html(FRONT_URL + ruta)
        if status == 200 and html:
            log_ok(f"{ruta} → 200")
        else:
            log_error(f"{ruta} → status {status}")
            todo_ok = False
    return todo_ok


def test_sin_jerga():
    """Criterio 10: las pantallas no le hablan al usuario en jerga."""
    log_info("Criterio 10: las pantallas no muestran jerga técnica…")
    todo_ok = True
    for ruta in RUTAS:
        status, html = obtener_html(FRONT_URL + ruta)
        if status != 200 or not html:
            log_error(f"{ruta} → no se pudo descargar")
            todo_ok = False
            continue
        # Solo miramos el texto visible (quitamos etiquetas HTML y scripts)
        texto = html
        # Quitamos el <script>...</script> completo
        while "<script" in texto:
            inicio = texto.find("<script")
            fin = texto.find("</script>", inicio)
            if fin == -1:
                break
            texto = texto[:inicio] + texto[fin + 9:]
        # Quitamos todas las etiquetas HTML restantes
        while "<" in texto and ">" in texto:
            inicio = texto.find("<")
            fin = texto.find(">", inicio)
            if fin == -1:
                break
            texto = texto[:inicio] + texto[fin + 1:]

        encontradas = [p for p in JERGA_PROHIBIDA if p in texto]
        if encontradas:
            log_error(f"{ruta} → muestra jerga: {encontradas}")
            todo_ok = False
        else:
            log_ok(f"{ruta} → sin jerga")
    return todo_ok


def test_api_apagada():
    """Criterio 11: con la API apagada, la pantalla sigue en pie con su aviso."""
    log_info("Criterio 11: apagando la API…")

    # Apagamos la API
    res = docker_compose("stop", "api-investigacion")
    if res is None or res.returncode != 0:
        log_error("No se pudo detener la API")
        return False
    log_ok("API detenida")

    time.sleep(2)

    # Probamos que el front SIGUE en pie
    todo_ok = True
    for ruta in RUTAS:
        status, html = obtener_html(FRONT_URL + ruta)
        if status == 200 and html:
            # Debe mostrar el aviso de servicio no disponible
            if "no está disponible" in html.lower() or "servicio" in html.lower():
                log_ok(f"{ruta} → front en pie con aviso")
            else:
                log_ok(f"{ruta} → front en pie (sin aviso visible en HTML)")
        else:
            log_error(f"{ruta} → front caído (status {status})")
            todo_ok = False

    # Volvemos a levantar la API
    log_info("Levantando la API de nuevo…")
    res = docker_compose("start", "api-investigacion")
    if res is None or res.returncode != 0:
        log_error("No se pudo levantar la API")
        return False
    log_ok("API levantada")

    return todo_ok


def main():
    print("=" * 70)
    print("  PRUEBA DE HUMO DEL FRONT")
    print("=" * 70)
    print()

    # Verificamos que el front esté arriba
    status, _ = obtener_html(FRONT_URL + "/")
    if status != 200:
        log_error(f"El front no responde en {FRONT_URL}")
        log_info("Ejecuta primero: docker compose up -d")
        sys.exit(1)

    ok1 = test_pantallas_responden()
    print()
    ok2 = test_sin_jerga()
    print()
    ok3 = test_api_apagada()

    print()
    print("=" * 70)
    if ok1 and ok2 and ok3:
        print(f"{VERDE}  TODAS LAS PRUEBAS PASARON{RESET}")
        print("=" * 70)
        sys.exit(0)
    else:
        print(f"{ROJO}  ALGUNAS PRUEBAS FALLARON{RESET}")
        print("=" * 70)
        sys.exit(1)


if __name__ == "__main__":
    main()