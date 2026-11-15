-- ============================================================
-- Base de datos del módulo INVESTIGACIÓN — investigacion_local
-- Motor: SQL Server 2016 o superior. Es el ÚNICO motor del proyecto.
--
-- Este script SE DERIVA del que entrega el curso
-- (ProyectosDeAula/db_scripts/sqlserver/investigacion.ss.sql). No es una
-- copia: le aplica cinco cambios, y aquí están todos, para que quien lo
-- abra sepa exactamente qué se tocó y por qué.
--
--   1. area_conocimiento.id pasa de INT a VARCHAR(6). Los datos del Excel
--      son códigos alfanuméricos ('1A01'), no enteros: como estaba, el
--      script no podía cargar su propio catálogo. Arrastra a
--      ac_linea.area_conocimiento, que lo referencia.        [C1]
--   2. area_conocimiento.disciplina pasa a VARCHAR(150): el valor más
--      largo del catálogo tiene 124 caracteres y no cabía en 60.  [C2]
--   3. area_aplicacion.nombre pasa a VARCHAR(150): el suyo tiene 129.
--   4. Las 16 tablas del módulo ganan 'activo BIT NOT NULL DEFAULT 1':
--      el borrado es LÓGICO (Artículo 6). rol y usuario ya lo traían. [C3]
--   5. Se corrige 'Cienias Naturales' -> 'Ciencias Naturales' en las 48
--      filas donde venía sin la c. Es un error de digitación de la
--      fuente: cargarlo tal cual lo dejaría a la vista en cada listado
--      y en cada informe.                                     [C9 · D-v1-7]
--
-- Los cinco están registrados como decisiones en
-- docs/spec_kit/versiones/v1_area_conocimiento/2_spec.md §6 y
-- 4_research.md. Ninguno se decidió sobre la marcha.
--
-- Las 19 tablas se crean COMPLETAS aunque la v1 solo use una: la base es
-- infraestructura dada (Artículo 5). Lo que crece por versiones es la API.
--
-- Datos: los catálogos vienen del Excel de referencia del módulo
-- (Mapa_conocimiento/04_Modelo_y_Base_de_datos/Base de Datos v6.xlsx).
-- termino_clave y linea_investigacion quedan VACÍAS a propósito: el Excel
-- no trae datos para ellas.
-- ============================================================

USE investigacion_local;
GO

-- ============================================================
-- LIMPIEZA (en orden inverso al de creación, por las claves foráneas)
-- ============================================================
IF OBJECT_ID('rol_usuario', 'U') IS NOT NULL DROP TABLE rol_usuario;
IF OBJECT_ID('rutarol', 'U') IS NOT NULL DROP TABLE rutarol;
IF OBJECT_ID('usuario', 'U') IS NOT NULL DROP TABLE usuario;
IF OBJECT_ID('ruta', 'U') IS NOT NULL DROP TABLE ruta;
IF OBJECT_ID('rol', 'U') IS NOT NULL DROP TABLE rol;
IF OBJECT_ID('aa_linea', 'U') IS NOT NULL DROP TABLE aa_linea;
IF OBJECT_ID('ods_linea', 'U') IS NOT NULL DROP TABLE ods_linea;
IF OBJECT_ID('ac_linea', 'U') IS NOT NULL DROP TABLE ac_linea;
IF OBJECT_ID('grupo_linea', 'U') IS NOT NULL DROP TABLE grupo_linea;
IF OBJECT_ID('semillero_linea', 'U') IS NOT NULL DROP TABLE semillero_linea;
IF OBJECT_ID('participa_grupo', 'U') IS NOT NULL DROP TABLE participa_grupo;
IF OBJECT_ID('participa_semillero', 'U') IS NOT NULL DROP TABLE participa_semillero;
IF OBJECT_ID('semillero', 'U') IS NOT NULL DROP TABLE semillero;
IF OBJECT_ID('grupo_investigacion', 'U') IS NOT NULL DROP TABLE grupo_investigacion;
IF OBJECT_ID('docente', 'U') IS NOT NULL DROP TABLE docente;
IF OBJECT_ID('linea_investigacion', 'U') IS NOT NULL DROP TABLE linea_investigacion;
IF OBJECT_ID('universidad', 'U') IS NOT NULL DROP TABLE universidad;
IF OBJECT_ID('termino_clave', 'U') IS NOT NULL DROP TABLE termino_clave;
IF OBJECT_ID('area_aplicacion', 'U') IS NOT NULL DROP TABLE area_aplicacion;
IF OBJECT_ID('objetivo_desarrollo_sostenible', 'U') IS NOT NULL DROP TABLE objetivo_desarrollo_sostenible;
IF OBJECT_ID('area_conocimiento', 'U') IS NOT NULL DROP TABLE area_conocimiento;
GO

-- ============================================================
-- TABLAS
-- ============================================================

-- Tabla: area_conocimiento
CREATE TABLE area_conocimiento (
    id VARCHAR(6) NOT NULL,
    gran_area VARCHAR(60) NOT NULL,
    area VARCHAR(60) NOT NULL,
    disciplina VARCHAR(150) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (id)
);

-- Tabla: objetivo_desarrollo_sostenible
CREATE TABLE objetivo_desarrollo_sostenible (
    id INT NOT NULL,
    nombre VARCHAR(60) NOT NULL,
    categoria VARCHAR(45) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (id)
);

-- Tabla: area_aplicacion
CREATE TABLE area_aplicacion (
    id INT NOT NULL,
    nombre VARCHAR(150) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (id)
);

-- Tabla: termino_clave
CREATE TABLE termino_clave (
    termino VARCHAR(30) NOT NULL,
    termino_ingles VARCHAR(30),
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (termino)
);

-- Tabla: universidad
CREATE TABLE universidad (
    id INT NOT NULL,
    nombre VARCHAR(60) NOT NULL,
    tipo VARCHAR(45) NOT NULL,
    ciudad VARCHAR(45) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (id)
);

-- Tabla: linea_investigacion
CREATE TABLE linea_investigacion (
    id INT IDENTITY(1,1) NOT NULL,
    nombre VARCHAR(45) NOT NULL,
    descripcion VARCHAR(256) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (id)
);

-- Tabla: docente
CREATE TABLE docente (
    cedula INT NOT NULL,
    nombres VARCHAR(60) NOT NULL,
    apellidos VARCHAR(60) NOT NULL,
    genero VARCHAR(12) NOT NULL,
    cargo VARCHAR(30) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    correo VARCHAR(70) NOT NULL,
    telefono VARCHAR(20) NOT NULL,
    url_cvlac VARCHAR(128) NOT NULL,
    fecha_actualizacion DATE NOT NULL,
    escalafon VARCHAR(45) NOT NULL,
    perfil VARCHAR(MAX) NOT NULL,
    cat_minciencia VARCHAR(45),
    conv_minciencia VARCHAR(45) NOT NULL,
    nacionalidaad VARCHAR(45) NOT NULL,
    linea_investigacion_principal INT,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (cedula),
    FOREIGN KEY (linea_investigacion_principal) REFERENCES linea_investigacion(id)
);

-- Tabla: grupo_investigacion
CREATE TABLE grupo_investigacion (
    id INT NOT NULL,
    nombre VARCHAR(60) NOT NULL,
    url_gruplac VARCHAR(128),
    categoria VARCHAR(10),
    convocatoria VARCHAR(10),
    fecha_fundacion DATE NOT NULL,
    universidsad INT,
    interno TINYINT NOT NULL,
    ambito VARCHAR(45) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    total_semilleros INT NOT NULL DEFAULT 0,
    PRIMARY KEY (id),
    FOREIGN KEY (universidsad) REFERENCES universidad(id)
);

-- Tabla: semillero
CREATE TABLE semillero (
    id INT NOT NULL,
    nombre VARCHAR(60) NOT NULL,
    fecha_fundacion DATE NOT NULL,
    grupo_investigacion INT NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    FOREIGN KEY (grupo_investigacion) REFERENCES grupo_investigacion(id)
);

-- Tabla: participa_semillero
CREATE TABLE participa_semillero (
    docente INT NOT NULL,
    semillero INT NOT NULL,
    rol VARCHAR(15) NOT NULL,
    fecha_inicio DATE NOT NULL,
    fecha_fin DATE,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (docente, semillero),
    FOREIGN KEY (docente) REFERENCES docente(cedula),
    FOREIGN KEY (semillero) REFERENCES semillero(id)
);

-- Tabla: participa_grupo
CREATE TABLE participa_grupo (
    docente_cedula INT NOT NULL,
    grupo_investigacion_id INT NOT NULL,
    rol VARCHAR(15) NOT NULL,
    fecha_inicio DATE NOT NULL,
    fecha_fin DATE,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (docente_cedula, grupo_investigacion_id),
    FOREIGN KEY (docente_cedula) REFERENCES docente(cedula),
    FOREIGN KEY (grupo_investigacion_id) REFERENCES grupo_investigacion(id)
);

-- Tabla: semillero_linea
CREATE TABLE semillero_linea (
    semillero INT NOT NULL,
    linea_investigacion INT NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (semillero, linea_investigacion),
    FOREIGN KEY (semillero) REFERENCES semillero(id),
    FOREIGN KEY (linea_investigacion) REFERENCES linea_investigacion(id)
);

-- Tabla: grupo_linea
CREATE TABLE grupo_linea (
    grupo_investigacion INT NOT NULL,
    linea_investigacion INT NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (grupo_investigacion, linea_investigacion),
    FOREIGN KEY (grupo_investigacion) REFERENCES grupo_investigacion(id),
    FOREIGN KEY (linea_investigacion) REFERENCES linea_investigacion(id)
);

-- Tabla: ac_linea
CREATE TABLE ac_linea (
    linea_investigacion INT NOT NULL,
    area_conocimiento VARCHAR(6) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (linea_investigacion, area_conocimiento),
    FOREIGN KEY (linea_investigacion) REFERENCES linea_investigacion(id),
    FOREIGN KEY (area_conocimiento) REFERENCES area_conocimiento(id)
);

-- Tabla: ods_linea
CREATE TABLE ods_linea (
    linea_investigacion INT NOT NULL,
    ods INT NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (linea_investigacion, ods),
    FOREIGN KEY (linea_investigacion) REFERENCES linea_investigacion(id),
    FOREIGN KEY (ods) REFERENCES objetivo_desarrollo_sostenible(id)
);

-- Tabla: aa_linea
CREATE TABLE aa_linea (
    area_aplicacion INT NOT NULL,
    linea_investigacion INT NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    PRIMARY KEY (area_aplicacion, linea_investigacion),
    FOREIGN KEY (area_aplicacion) REFERENCES area_aplicacion(id),
    FOREIGN KEY (linea_investigacion) REFERENCES linea_investigacion(id)
);

-- Tabla: rol
CREATE TABLE rol (
    id INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL UNIQUE,
    descripcion VARCHAR(MAX),
    activo BIT DEFAULT 1,
    fecha_creacion DATETIME DEFAULT GETDATE()
);
-- Tabla: ruta (NUEVA EN V3)
CREATE TABLE ruta (
    id INT IDENTITY(1,1) NOT NULL,
    nombre VARCHAR(100) NOT NULL,
    descripcion VARCHAR(200) NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT uq_ruta UNIQUE (nombre)
);
GO

-- Tabla: usuario
CREATE TABLE usuario (
    id INT IDENTITY(1,1) PRIMARY KEY,
    username VARCHAR(100) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    nombre_completo VARCHAR(200),
    activo BIT DEFAULT 1,
    fecha_creacion DATETIME DEFAULT GETDATE(),
    fecha_actualizacion DATETIME DEFAULT GETDATE()
);

-- Tabla: rol_usuario
CREATE TABLE rol_usuario (
    usuario_id INT NOT NULL,
    rol_id INT NOT NULL,
    PRIMARY KEY (usuario_id, rol_id),
    FOREIGN KEY (usuario_id) REFERENCES usuario(id) ON DELETE CASCADE,
    FOREIGN KEY (rol_id) REFERENCES rol(id) ON DELETE CASCADE
);
GO

-- Tabla: rutarol (NUEVA EN V3)
CREATE TABLE rutarol (
    ruta_id INT NOT NULL,
    rol_id INT NOT NULL,
    PRIMARY KEY (ruta_id, rol_id),
    FOREIGN KEY (ruta_id) REFERENCES ruta(id) ON DELETE CASCADE,
    FOREIGN KEY (rol_id) REFERENCES rol(id) ON DELETE CASCADE
);
GO


-- ============================================================
-- DATOS DE REFERENCIA
-- ============================================================

-- universidad: 6 filas
INSERT INTO universidad (id, nombre, tipo, ciudad) VALUES
    (1, 'Universidad de San Buenaventura - Bogotá', 'Seccional', 'Bogotá'),
    (2, 'Universidad de San Buenaventura - Cali', 'Seccional', 'Cali'),
    (3, 'Universidad de San Buenaventura - Cartagena', 'Seccional', 'Cartagena'),
    (4, 'Universidad de San Buenaventura - Medellín', 'Seccional', 'Medellín'),
    (5, 'Universidad de San Buenaventura - Medellín', 'Extensión', 'Armenia'),
    (6, 'Universidad de San Buenaventura - Medellín', 'Extensión', 'Ibagué');
GO

-- objetivo_desarrollo_sostenible: 17 filas
INSERT INTO objetivo_desarrollo_sostenible (id, nombre, categoria) VALUES
    (1, 'Fin de la Pobreza', 'Social'),
    (2, 'Hambre cero', 'Social'),
    (3, 'Salud y bienestar', 'Social'),
    (4, 'Educación de calidad', 'Social'),
    (5, 'Igualdad de género', 'Social'),
    (6, 'Agua limpia y saneamiento', 'Ambientales'),
    (7, 'Energía asequible y no contaminante', 'Económicos'),
    (8, 'Trabajo decente y crecimiento económico', 'Económicos'),
    (9, 'Industria, Innovación e Infraestructura', 'Económicos'),
    (10, 'Reducción de las desigualdades', 'Económicos'),
    (11, 'Ciudades y Comunidades Sostenibles', 'Económicos'),
    (12, 'Producción y consumo Responsables', 'Ambientales'),
    (13, 'Acción por el clima', 'Ambientales'),
    (14, 'Vida Submarina', 'Ambientales'),
    (15, 'Vide de ecosistemas terrestres', 'Ambientales'),
    (16, 'Paz, Justicia e instituciones sólidas', 'Estrategicos'),
    (17, 'Alianzas para lograr los objetivos', 'Estrategicos');
GO

-- area_aplicacion: 21 filas
INSERT INTO area_aplicacion (id, nombre) VALUES
    (1, 'Agricultura, ganadería, caza, silvicultura y pesca'),
    (2, 'Explotación de minas y canteras'),
    (3, 'Industriasmanufactureras'),
    (4, 'Suministro de electricidad, gas, vapor y aire acondicionado'),
    (5, 'Distribución de agua; evacuación y tratamiento de aguas residuales, gestión de desechos y actividades de saneamiento ambiental'),
    (6, 'Construcción'),
    (7, 'Comercio al por mayor y al por menor; reparación de vehículos automotores y motocicletas'),
    (8, 'Transporte y almacenamiento'),
    (9, 'Alojamiento y servicios de comida'),
    (10, 'Información y comunicaciones'),
    (11, 'Actividades financieras y de seguros'),
    (12, 'Actividades inmobiliarias'),
    (13, 'Actividades profesionales, científicas y técnicas'),
    (14, 'Actividades de servicios administrativos y de apoyo'),
    (15, 'Administración pública y defensa; planes de seguridad social de afiliación obligatoria'),
    (16, 'Educación'),
    (17, 'Actividades de atención de la salud humana y de asistencia social'),
    (18, 'Actividades artísticas, de entretenimiento y recreación'),
    (19, 'Otras actividades de servicios'),
    (20, 'Actividades de los hogares en calidad de empleadores'),
    (21, 'Actividades de organizaciones y entidades extraterritoriales');
GO

-- area_conocimiento: 218 filas
INSERT INTO area_conocimiento (id, gran_area, area, disciplina) VALUES
    ('1A01', 'Ciencias Naturales', 'Matemáticas', 'Matemáticas puras'),
    ('1A02', 'Ciencias Naturales', 'Matemáticas', 'Matemáticas aplicadas'),
    ('1A03', 'Ciencias Naturales', 'Matemáticas', 'Estadística y probabilidades (investigación en metodologías)'),
    ('1B01', 'Ciencias Naturales', 'Coputación y ciencias de la información', 'Ciencias de la Computación'),
    ('1B02', 'Ciencias Naturales', 'Coputación y ciencias de la información', 'Ciencias de la Información y bioinformática (hardware en 2.B y aspectos sociales en 5.8)'),
    ('1C01', 'Ciencias Naturales', 'Ciencias físicas', 'Física Atómica, molecular y química'),
    ('1C02', 'Ciencias Naturales', 'Ciencias físicas', 'Física de la materia'),
    ('1C03', 'Ciencias Naturales', 'Ciencias físicas', 'Física de partículas y campos'),
    ('1C04', 'Ciencias Naturales', 'Ciencias físicas', 'Física nuclear'),
    ('1C05', 'Ciencias Naturales', 'Ciencias físicas', 'Física de plasmas y fluidos'),
    ('1C06', 'Ciencias Naturales', 'Ciencias físicas', 'Óptica'),
    ('1C07', 'Ciencias Naturales', 'Ciencias físicas', 'Acústica'),
    ('1C08', 'Ciencias Naturales', 'Ciencias físicas', 'Astronomía'),
    ('1D01', 'Ciencias Naturales', 'Ciencias químicas', 'Química orgánica'),
    ('1D02', 'Ciencias Naturales', 'Ciencias químicas', 'Química inorgánica y nuclear'),
    ('1D03', 'Ciencias Naturales', 'Ciencias químicas', 'Química física'),
    ('1D04', 'Ciencias Naturales', 'Ciencias químicas', 'Ciencia de los polímeros'),
    ('1D05', 'Ciencias Naturales', 'Ciencias químicas', 'Electroquímica'),
    ('1D06', 'Ciencias Naturales', 'Ciencias químicas', 'Química de los coloides'),
    ('1D07', 'Ciencias Naturales', 'Ciencias químicas', 'Química analítica'),
    ('1E01', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Geociencias (multidisciplinario)'),
    ('1E02', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Mineralogía'),
    ('1E03', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Paleontología'),
    ('1E04', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Geoquímica y geofísica'),
    ('1E05', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Geografía Física'),
    ('1E06', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Geología'),
    ('1E07', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Vulcanología'),
    ('1E08', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Ciencias del medio ambiente (aspectos sociales en 5.G)'),
    ('1E09', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Meteorología y ciencias atmosféricas'),
    ('1E10', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Investicación del clima.'),
    ('1E11', 'Ciencias Naturales', 'Ciencias de la tierra y medioambientales', 'Oceanografía, hidrología y recursos del agua'),
    ('1F01', 'Ciencias Naturales', 'Ciencias biológicas', 'Biología celular y microbiología'),
    ('1F02', 'Ciencias Naturales', 'Ciencias biológicas', 'Virología'),
    ('1F03', 'Ciencias Naturales', 'Ciencias biológicas', 'Bioquímica y biología molecular'),
    ('1F04', 'Ciencias Naturales', 'Ciencias biológicas', 'Métodos de investigación en bioquímica'),
    ('1F05', 'Ciencias Naturales', 'Ciencias biológicas', 'Micología'),
    ('1F06', 'Ciencias Naturales', 'Ciencias biológicas', 'Biofísica'),
    ('1F07', 'Ciencias Naturales', 'Ciencias biológicas', 'Genética y herencia (aspectos médicos en 3)'),
    ('1F08', 'Ciencias Naturales', 'Ciencias biológicas', 'Biología reproductiva (aspectos médicos en 3)'),
    ('1F09', 'Ciencias Naturales', 'Ciencias biológicas', 'Biología del desarrollo'),
    ('1F10', 'Ciencias Naturales', 'Ciencias biológicas', 'Botánica y ciencias de las plantas'),
    ('1F11', 'Ciencias Naturales', 'Ciencias biológicas', 'Zoología, Ornitología, Entomología, ciencias biológicas del comportamiento'),
    ('1F12', 'Ciencias Naturales', 'Ciencias biológicas', 'Biología marina del agua'),
    ('1F13', 'Ciencias Naturales', 'Ciencias biológicas', 'Ecología'),
    ('1F14', 'Ciencias Naturales', 'Ciencias biológicas', 'Conservación de la biodiversidad'),
    ('1F15', 'Ciencias Naturales', 'Ciencias biológicas', 'Biología (Teórica, matemática, criobiología, evolutiva…)'),
    ('1F16', 'Ciencias Naturales', 'Ciencias biológicas', 'Otras Biologías'),
    ('1G01', 'Ciencias Naturales', 'Otras ciencias naturales', 'Otras ciencias naturales'),
    ('2A01', 'Ingeniería y Tecnología', 'Ingeniería civil', 'Ingeniería civil'),
    ('2A02', 'Ingeniería y Tecnología', 'Ingeniería civil', 'Ingeniería arquitectónica'),
    ('2A03', 'Ingeniería y Tecnología', 'Ingeniería civil', 'Ingeniería de la construcción'),
    ('2A04', 'Ingeniería y Tecnología', 'Ingeniería civil', 'Ingeniería estructural y municipal'),
    ('2A05', 'Ingeniería y Tecnología', 'Ingeniería civil', 'Ingeniería del transporte'),
    ('2B01', 'Ingeniería y Tecnología', 'Ingenierías Eléctrica, Electrónica e Informática', 'Ingeniería eléctrica y electrónica'),
    ('2B02', 'Ingeniería y Tecnología', 'Ingenierías Eléctrica, Electrónica e Informática', 'Robótica y control automático'),
    ('2B03', 'Ingeniería y Tecnología', 'Ingenierías Eléctrica, Electrónica e Informática', 'Automatización y sistemas de control'),
    ('2B04', 'Ingeniería y Tecnología', 'Ingenierías Eléctrica, Electrónica e Informática', 'Ingeniería de sistemas y comunicaciones'),
    ('2B05', 'Ingeniería y Tecnología', 'Ingenierías Eléctrica, Electrónica e Informática', 'Telecomunicaciones'),
    ('2B06', 'Ingeniería y Tecnología', 'Ingenierías Eléctrica, Electrónica e Informática', 'Hardware y arquitectura de computadores'),
    ('2C01', 'Ingeniería y Tecnología', 'Ingeniería Mecánica', 'Ingeniería mecánica'),
    ('2C02', 'Ingeniería y Tecnología', 'Ingeniería Mecánica', 'Mecánica aplicada'),
    ('2C03', 'Ingeniería y Tecnología', 'Ingeniería Mecánica', 'Termodinámica'),
    ('2C04', 'Ingeniería y Tecnología', 'Ingeniería Mecánica', 'Ingeniería aeroespacial'),
    ('2C05', 'Ingeniería y Tecnología', 'Ingeniería Mecánica', 'Ingeniería nuclear (física nuclear en 1.C)'),
    ('2C06', 'Ingeniería y Tecnología', 'Ingeniería Mecánica', 'Ingeniería de audio'),
    ('2D01', 'Ingeniería y Tecnología', 'Ingeniería Química', 'Ingeniería química (plantas y productos)'),
    ('2D02', 'Ingeniería y Tecnología', 'Ingeniería Química', 'Ingeniería de procesos'),
    ('2E01', 'Ingeniería y Tecnología', 'Ingeniería de los Materiales', 'Ingeniería mecánica'),
    ('2E02', 'Ingeniería y Tecnología', 'Ingeniería de los Materiales', 'Cerámicos'),
    ('2E03', 'Ingeniería y Tecnología', 'Ingeniería de los Materiales', 'Recubrimientos y películas'),
    ('2E04', 'Ingeniería y Tecnología', 'Ingeniería de los Materiales', 'Compuestos (laminados, plásticos reforzados, fira sintéticas y naturales, e ECA.)'),
    ('2E05', 'Ingeniería y Tecnología', 'Ingeniería de los Materiales', 'Papel y madera'),
    ('2E06', 'Ingeniería y Tecnología', 'Ingeniería de los Materiales', 'Textiles (Nanomateriales en 2.J y biomateriales en 2.I)'),
    ('2F01', 'Ingeniería y Tecnología', 'Ingeniería Médica', 'Ingeniería médica'),
    ('2F02', 'Ingeniería y Tecnología', 'Ingeniería Médica', 'Tecnología médica de laboratorio (análisis de muestras, tecnologías para el diagnóstico)'),
    ('2G01', 'Ingeniería y Tecnología', 'Ingeniería Ambiental', 'Ingeniería ambiental y geológica'),
    ('2G02', 'Ingeniería y Tecnología', 'Ingeniería Ambiental', 'Geotécnicas'),
    ('2G03', 'Ingeniería y Tecnología', 'Ingeniería Ambiental', 'Ingeniería del petróleo (combustibles, aceites), energía y combustibles'),
    ('2G04', 'Ingeniería y Tecnología', 'Ingeniería Ambiental', 'Sensores remotos'),
    ('2G05', 'Ingeniería y Tecnología', 'Ingeniería Ambiental', 'Mineria y procesamiento de minerales'),
    ('2G06', 'Ingeniería y Tecnología', 'Ingeniería Ambiental', 'Ingeniería marina, naves'),
    ('2G07', 'Ingeniería y Tecnología', 'Ingeniería Ambiental', 'Ingeniería oceanográfica'),
    ('2H01', 'Ingeniería y Tecnología', 'Biotecnología Ambiental', 'Biotecnología industrial'),
    ('2H02', 'Ingeniería y Tecnología', 'Biotecnología Ambiental', 'Bioremediación, biotecnología para el diagnóstico (Chips ADN y biosensores) en manejo ambiental'),
    ('2H03', 'Ingeniería y Tecnología', 'Biotecnología Ambiental', 'Ética relacionada con biotecnología ambiental'),
    ('2I01', 'Ingeniería y Tecnología', 'Biotecnología Industrial', 'Biotecnología industrial'),
    ('2I02', 'Ingeniería y Tecnología', 'Biotecnología Industrial', 'Tecnologías de bioprocesamiento, biocatálisis, fermentación'),
    ('2I03', 'Ingeniería y Tecnología', 'Biotecnología Industrial', 'Bioproductos (productos que se manufacturan usando biotecnología)'),
    ('2J01', 'Ingeniería y Tecnología', 'Nanotecnología', 'Nanomateriales (producción y propiedades)'),
    ('2J02', 'Ingeniería y Tecnología', 'Nanotecnología', 'Nanoprocesos (aplicaciones a nanoescala) (biomateriales en 2.I)'),
    ('2K01', 'Ingeniería y Tecnología', 'Otras Ingenierías y tecnologías', 'Alimentos y bebidas'),
    ('2K02', 'Ingeniería y Tecnología', 'Otras Ingenierías y tecnologías', 'Otras ingenierías y tecnologías'),
    ('2K03', 'Ingeniería y Tecnología', 'Otras Ingenierías y tecnologías', 'Ingeniería de producción'),
    ('2K04', 'Ingeniería y Tecnología', 'Otras Ingenierías y tecnologías', 'Ingeniería Industrial'),
    ('3A01', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Anatomía y morfología (ciencias vegetales en 1.F)'),
    ('3A02', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Genética humana'),
    ('3A03', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Inmunología'),
    ('3A04', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Neurociencias'),
    ('3A05', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Farmacología y farmacia'),
    ('3A06', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Medicina química'),
    ('3A07', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Toxicología'),
    ('3A08', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Fisiología (incluye citología)'),
    ('3A09', 'Ciencias Médicas y de la Salud', 'Medicina básica', 'Patología'),
    ('3B01', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Andrología'),
    ('3B02', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Obstetricia y ginecología'),
    ('3B03', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Pediatría'),
    ('3B04', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Cardiovascular'),
    ('3B05', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Vascular periférico'),
    ('3B06', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Hematología'),
    ('3B07', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Respiratoria'),
    ('3B08', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Cuidado crítico y de emergencia'),
    ('3B09', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Anestesiología'),
    ('3B10', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Ortopédica'),
    ('3B11', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Cirugía'),
    ('3B12', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Radiología, medicina nuclear y de imágenes'),
    ('3B13', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Trasplantes'),
    ('3B14', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Odontología, cirugía oral y medicina oral'),
    ('3B15', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Dermatología y enfermedades venéreas'),
    ('3B16', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Alergias'),
    ('3B17', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Reumatología'),
    ('3B18', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Endocrinología y metabolismo (incluye diabetes y trastornos hormonales)'),
    ('3B19', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Gastroenterología y hepatología'),
    ('3B20', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Urología y nefrología'),
    ('3B21', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Oncología'),
    ('3B22', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Oftalmología'),
    ('3B23', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Otorrinolaringología'),
    ('3B24', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Psiquiatría'),
    ('3B25', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Neurología clínica'),
    ('3B26', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Geriatría'),
    ('3B27', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Medicina general e interna'),
    ('3B28', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Otros temas de medicina clínica'),
    ('3B29', 'Ciencias Médicas y de la Salud', 'Medicina Clínica', 'Medicina complementaria (sistemas alternativos)'),
    ('3C01', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Ciencias del cuidado de la salud y servicios (administración de hospitales y financiamiento)'),
    ('3C02', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Políticas de salud y servicios'),
    ('3C03', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Enfermería'),
    ('3C04', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Nutrición y dietas'),
    ('3C05', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Salud pública'),
    ('3C06', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Medicina tropical'),
    ('3C07', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Parasitología'),
    ('3C08', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'enfermedades infecciosas'),
    ('3C09', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Epidemiología'),
    ('3C10', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Salud ocupacional'),
    ('3C11', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Ciencias del deporte'),
    ('3C12', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Ciencias socio biomédicas (planificación familiar, salud sexual, efectos políticos y sociales de la investigación biomédica)'),
    ('3C13', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Ética'),
    ('3C14', 'Ciencias Médicas y de la Salud', 'Ciencias de la Salud', 'Abuso de sustancias'),
    ('3D01', 'Ciencias Médicas y de la Salud', 'Biotecnología en Salud', 'Biotecnología relacionada con la salud'),
    ('3D02', 'Ciencias Médicas y de la Salud', 'Biotecnología en Salud', 'Tecnologías para la manipulación de células, tejidos, órganos o el organismo (reporducción asistida)'),
    ('3D03', 'Ciencias Médicas y de la Salud', 'Biotecnología en Salud', 'Tecnología para la identificación y funcionamiento del ADN, proteinas y encimas y como influencian la enfermedad'),
    ('3D04', 'Ciencias Médicas y de la Salud', 'Biotecnología en Salud', 'Biomateriales (relacionados con implantes, dispositivos, sensores)'),
    ('3D05', 'Ciencias Médicas y de la Salud', 'Biotecnología en Salud', 'Ética relacionada con la biomedicina.'),
    ('3E01', 'Ciencias Médicas y de la Salud', 'Otras Ciencias Médicas', 'Forénsicas'),
    ('3E02', 'Ciencias Médicas y de la Salud', 'Otras Ciencias Médicas', 'Otras ciencias médicas'),
    ('3E03', 'Ciencias Médicas y de la Salud', 'Otras Ciencias Médicas', 'Fonoaudiología'),
    ('4A01', 'Ciencias Agrícolas', 'Agricultura, Silvicultura y Pesca', 'Agricultura'),
    ('4A02', 'Ciencias Agrícolas', 'Agricultura, Silvicultura y Pesca', 'Forestal'),
    ('4A03', 'Ciencias Agrícolas', 'Agricultura, Silvicultura y Pesca', 'Pesca'),
    ('4A04', 'Ciencias Agrícolas', 'Agricultura, Silvicultura y Pesca', 'Ciencias del suelo'),
    ('4A05', 'Ciencias Agrícolas', 'Agricultura, Silvicultura y Pesca', 'Horticultura y viticultura'),
    ('4A06', 'Ciencias Agrícolas', 'Agricultura, Silvicultura y Pesca', 'Agronomía'),
    ('4A07', 'Ciencias Agrícolas', 'Agricultura, Silvicultura y Pesca', 'Protección y nutrición de las plantas'),
    ('4B01', 'Ciencias Agrícolas', 'Ciencias animales y lechería', 'Ciencias animales y lechería'),
    ('4B02', 'Ciencias Agrícolas', 'Ciencias animales y lechería', 'Crías y mascotas'),
    ('4C01', 'Ciencias Agrícolas', 'Ciencias Veterinarias', 'Ciencias Veterinarias'),
    ('4D01', 'Ciencias Agrícolas', 'Biotecnología Agrícola', 'Biotecnología agrícola y de alimentos'),
    ('4D02', 'Ciencias Agrícolas', 'Biotecnología Agrícola', 'Tecnología MG, clonamiento de ganado, selección asistida, diagnóstico'),
    ('4D03', 'Ciencias Agrícolas', 'Biotecnología Agrícola', 'Ética relacionada a la biotecnología agrícola'),
    ('4E01', 'Ciencias Agrícolas', 'Otras Ciencias Agrícolas', 'Otras ciencias Agrícolas'),
    ('5A01', 'Ciencias Sociales', 'Psicología', 'Psicología (incluye relaciones hombre-máquina)'),
    ('5A02', 'Ciencias Sociales', 'Psicología', 'Psicología (incluye terapias de aprendizaje, habla, visual y otras discapacidades físicas y mentales'),
    ('5B01', 'Ciencias Sociales', 'Economía y Negocios', 'Economía'),
    ('5B02', 'Ciencias Sociales', 'Economía y Negocios', 'Econometría'),
    ('5B03', 'Ciencias Sociales', 'Economía y Negocios', 'Relaciones Industriales'),
    ('5B04', 'Ciencias Sociales', 'Economía y Negocios', 'Negocios y Management'),
    ('5C01', 'Ciencias Sociales', 'Ciencias de la Educación', 'Educación general (incluye capacitación, pedagogía)'),
    ('5C02', 'Ciencias Sociales', 'Ciencias de la Educación', 'Educación especial (para estudios dotados y aquellos con dificultades del aprendizaje)'),
    ('5D01', 'Ciencias Sociales', 'Sociología', 'Sociología'),
    ('5D02', 'Ciencias Sociales', 'Sociología', 'Demografía'),
    ('5D03', 'Ciencias Sociales', 'Sociología', 'Antropología'),
    ('5D04', 'Ciencias Sociales', 'Sociología', 'Etnografía'),
    ('5D05', 'Ciencias Sociales', 'Sociología', 'Temas especiales (Estudios de género, Temas sociales, Estudios de la familia, Trabajo social)'),
    ('5E01', 'Ciencias Sociales', 'Derecho', 'Derecho'),
    ('5E02', 'Ciencias Sociales', 'Derecho', 'Penal'),
    ('5F01', 'Ciencias Sociales', 'Ciencias Políticas', 'Ciencias Políticas'),
    ('5F02', 'Ciencias Sociales', 'Ciencias Políticas', 'Administración Pública'),
    ('5F03', 'Ciencias Sociales', 'Ciencias Políticas', 'teoría organizacional'),
    ('5G01', 'Ciencias Sociales', 'Geografía Social y Económica', 'Ciencias ambientales'),
    ('5G02', 'Ciencias Sociales', 'Geografía Social y Económica', 'Geografía económica y cultural'),
    ('5G03', 'Ciencias Sociales', 'Geografía Social y Económica', 'Estudios urbanos (planificación y desarrollo)'),
    ('5G04', 'Ciencias Sociales', 'Geografía Social y Económica', 'Planificación del transporte y aspectos sociales del transporte'),
    ('5H01', 'Ciencias Sociales', 'Periodismo y Comunicaciones', 'Periodismo'),
    ('5H02', 'Ciencias Sociales', 'Periodismo y Comunicaciones', 'Ciencias de la Información (aspectos sociales)'),
    ('5H03', 'Ciencias Sociales', 'Periodismo y Comunicaciones', 'Bibliotecología'),
    ('5H04', 'Ciencias Sociales', 'Periodismo y Comunicaciones', 'Medios y comunicación social'),
    ('5I01', 'Ciencias Sociales', 'Otras Ciencias Sociales', 'Ciencias Sociales, interdisciplinaria'),
    ('5I02', 'Ciencias Sociales', 'Otras Ciencias Sociales', 'Otras Ciencias Sociales'),
    ('6A01', 'Humanidades', 'Historia y Arqueología', 'Historia (historia de la ciencia y tecnología en 6C)'),
    ('6A02', 'Humanidades', 'Historia y Arqueología', 'Arqueología'),
    ('6A03', 'Humanidades', 'Historia y Arqueología', 'Historia de Colombia'),
    ('6B01', 'Humanidades', 'Idiomas y Literatura', 'Estudios generales del lenguaje'),
    ('6B02', 'Humanidades', 'Idiomas y Literatura', 'Idiomas específicos'),
    ('6B03', 'Humanidades', 'Idiomas y Literatura', 'Estudios literarios'),
    ('6B04', 'Humanidades', 'Idiomas y Literatura', 'Teoría literaria'),
    ('6B05', 'Humanidades', 'Idiomas y Literatura', 'Literatura específica'),
    ('6B06', 'Humanidades', 'Idiomas y Literatura', 'Lingüística'),
    ('6C01', 'Humanidades', 'Otras historias', 'Historia de la Ciencia y la Tecnología'),
    ('6C02', 'Humanidades', 'Otras historias', 'Otras historias especializadas (Se incluye Histora del Arte)'),
    ('6D01', 'Humanidades', 'Arte', 'Artes plásticas y visules'),
    ('6D02', 'Humanidades', 'Arte', 'Música y musicología'),
    ('6D03', 'Humanidades', 'Arte', 'Danza o Artes danzarías'),
    ('6D04', 'Humanidades', 'Arte', 'Teatro, dramaturgia o Artes escénicas'),
    ('6D05', 'Humanidades', 'Arte', 'Otras artes'),
    ('6D06', 'Humanidades', 'Arte', 'Artes audiovisuales'),
    ('6D07', 'Humanidades', 'Arte', 'Arquitectura y urbanismo'),
    ('6D08', 'Humanidades', 'Arte', 'Diseño'),
    ('6E01', 'Humanidades', 'Otras Humanidades', 'Otras humanidades (Se incluye Estudios del folclor)'),
    ('6E02', 'Humanidades', 'Otras Humanidades', 'Filosofía'),
    ('6E03', 'Humanidades', 'Otras Humanidades', 'Teología');
GO
-- ============================================================
-- TRIGGER DE LA V2: Contador automático de semilleros
-- ============================================================
-- Escucha INSERT, UPDATE y DELETE. 
-- Con borrado lógico, retirar un semillero es un UPDATE.
-- Si solo escuchara INSERT y DELETE, el contador no bajaría al retirar.
-- ============================================================

CREATE TRIGGER trg_contar_semilleros
ON semillero
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Actualiza el contador SOLO para los grupos afectados por la operación
    UPDATE g
    SET g.total_semilleros = (
        SELECT COUNT(*)
        FROM semillero s
        WHERE s.grupo_investigacion = g.id AND s.activo = 1
    )
    FROM grupo_investigacion g
    WHERE g.id IN (
        SELECT grupo_investigacion FROM inserted
        UNION
        SELECT grupo_investigacion FROM deleted
    );
END;
GO


-- ============================================================
-- PROCEDIMIENTOS ALMACENADOS - TABLAS DE LA V1 (30 SPs)
-- ============================================================

-- ==========================================
-- SPs para area_conocimiento
-- ==========================================
CREATE PROCEDURE sp_listar_area_conocimiento
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, gran_area AS GranArea, area AS Area, disciplina AS Disciplina, activo 
    FROM area_conocimiento WHERE activo = 1 ORDER BY id;
END;
GO

CREATE PROCEDURE sp_consultar_area_conocimiento
    @Id VARCHAR(6)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, gran_area AS GranArea, area AS Area, disciplina AS Disciplina, activo 
    FROM area_conocimiento WHERE id = @Id AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_area_conocimiento
    @Id VARCHAR(6), @GranArea VARCHAR(60), @Area VARCHAR(60), @Disciplina VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO area_conocimiento (id, gran_area, area, disciplina, activo)
    VALUES (@Id, @GranArea, @Area, @Disciplina, 1);
    SELECT id, gran_area AS GranArea, area AS Area, disciplina AS Disciplina, activo 
    FROM area_conocimiento WHERE id = @Id;
END;
GO

CREATE PROCEDURE sp_actualizar_area_conocimiento
    @Id VARCHAR(6), @GranArea VARCHAR(60), @Area VARCHAR(60), @Disciplina VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE area_conocimiento 
    SET gran_area = @GranArea, area = @Area, disciplina = @Disciplina
    WHERE id = @Id AND activo = 1;
    SELECT id, gran_area AS GranArea, area AS Area, disciplina AS Disciplina, activo 
    FROM area_conocimiento WHERE id = @Id;
END;
GO

CREATE PROCEDURE sp_eliminar_area_conocimiento
    @Id VARCHAR(6)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE area_conocimiento SET activo = 0 WHERE id = @Id AND activo = 1;
END;
GO


-- ==========================================
-- SPs para objetivo_desarrollo_sostenible
-- ==========================================
CREATE PROCEDURE sp_listar_objetivo_desarrollo_sostenible
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, nombre AS Nombre, categoria AS Categoria, activo 
    FROM objetivo_desarrollo_sostenible WHERE activo = 1 ORDER BY id;
END;
GO

CREATE PROCEDURE sp_consultar_objetivo_desarrollo_sostenible
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, nombre AS Nombre, categoria AS Categoria, activo 
    FROM objetivo_desarrollo_sostenible WHERE id = @Id AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_objetivo_desarrollo_sostenible
    @Id INT, @Nombre VARCHAR(60), @Categoria VARCHAR(45)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO objetivo_desarrollo_sostenible (id, nombre, categoria, activo)
    VALUES (@Id, @Nombre, @Categoria, 1);
    SELECT id, nombre AS Nombre, categoria AS Categoria, activo 
    FROM objetivo_desarrollo_sostenible WHERE id = @Id;
END;
GO

CREATE PROCEDURE sp_actualizar_objetivo_desarrollo_sostenible
    @Id INT, @Nombre VARCHAR(60), @Categoria VARCHAR(45)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE objetivo_desarrollo_sostenible 
    SET nombre = @Nombre, categoria = @Categoria
    WHERE id = @Id AND activo = 1;
    SELECT id, nombre AS Nombre, categoria AS Categoria, activo 
    FROM objetivo_desarrollo_sostenible WHERE id = @Id;
END;
GO

CREATE PROCEDURE sp_eliminar_objetivo_desarrollo_sostenible
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE objetivo_desarrollo_sostenible SET activo = 0 WHERE id = @Id AND activo = 1;
END;
GO


-- ==========================================
-- SPs para area_aplicacion
-- ==========================================
CREATE PROCEDURE sp_listar_area_aplicacion
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, nombre AS Nombre, activo 
    FROM area_aplicacion WHERE activo = 1 ORDER BY id;
END;
GO

CREATE PROCEDURE sp_consultar_area_aplicacion
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, nombre AS Nombre, activo 
    FROM area_aplicacion WHERE id = @Id AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_area_aplicacion
    @Id INT, @Nombre VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO area_aplicacion (id, nombre, activo)
    VALUES (@Id, @Nombre, 1);
    SELECT id, nombre AS Nombre, activo 
    FROM area_aplicacion WHERE id = @Id;
END;
GO

CREATE PROCEDURE sp_actualizar_area_aplicacion
    @Id INT, @Nombre VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE area_aplicacion SET nombre = @Nombre WHERE id = @Id AND activo = 1;
    SELECT id, nombre AS Nombre, activo 
    FROM area_aplicacion WHERE id = @Id;
END;
GO

CREATE PROCEDURE sp_eliminar_area_aplicacion
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE area_aplicacion SET activo = 0 WHERE id = @Id AND activo = 1;
END;
GO


-- ==========================================
-- SPs para termino_clave (PK es texto)
-- ==========================================
CREATE PROCEDURE sp_listar_termino_clave
AS
BEGIN
    SET NOCOUNT ON;
    SELECT termino AS Termino, termino_ingles AS TerminoIngles, activo 
    FROM termino_clave WHERE activo = 1 ORDER BY termino;
END;
GO

CREATE PROCEDURE sp_consultar_termino_clave
    @Termino VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT termino AS Termino, termino_ingles AS TerminoIngles, activo 
    FROM termino_clave WHERE termino = @Termino AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_termino_clave
    @Termino VARCHAR(30), @TerminoIngles VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO termino_clave (termino, termino_ingles, activo)
    VALUES (@Termino, @TerminoIngles, 1);
    SELECT termino AS Termino, termino_ingles AS TerminoIngles, activo 
    FROM termino_clave WHERE termino = @Termino;
END;
GO

CREATE PROCEDURE sp_actualizar_termino_clave
    @Termino VARCHAR(30), @TerminoIngles VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE termino_clave SET termino_ingles = @TerminoIngles WHERE termino = @Termino AND activo = 1;
    SELECT termino AS Termino, termino_ingles AS TerminoIngles, activo 
    FROM termino_clave WHERE termino = @Termino;
END;
GO

CREATE PROCEDURE sp_eliminar_termino_clave
    @Termino VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE termino_clave SET activo = 0 WHERE termino = @Termino AND activo = 1;
END;
GO


-- ==========================================
-- SPs para universidad
-- ==========================================
CREATE PROCEDURE sp_listar_universidad
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, nombre AS Nombre, tipo AS Tipo, ciudad AS Ciudad, activo 
    FROM universidad WHERE activo = 1 ORDER BY id;
END;
GO

CREATE PROCEDURE sp_consultar_universidad
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, nombre AS Nombre, tipo AS Tipo, ciudad AS Ciudad, activo 
    FROM universidad WHERE id = @Id AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_universidad
    @Id INT, @Nombre VARCHAR(60), @Tipo VARCHAR(45), @Ciudad VARCHAR(45)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO universidad (id, nombre, tipo, ciudad, activo)
    VALUES (@Id, @Nombre, @Tipo, @Ciudad, 1);
    SELECT id, nombre AS Nombre, tipo AS Tipo, ciudad AS Ciudad, activo 
    FROM universidad WHERE id = @Id;
END;
GO

CREATE PROCEDURE sp_actualizar_universidad
    @Id INT, @Nombre VARCHAR(60), @Tipo VARCHAR(45), @Ciudad VARCHAR(45)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE universidad 
    SET nombre = @Nombre, tipo = @Tipo, ciudad = @Ciudad
    WHERE id = @Id AND activo = 1;
    SELECT id, nombre AS Nombre, tipo AS Tipo, ciudad AS Ciudad, activo 
    FROM universidad WHERE id = @Id;
END;
GO

CREATE PROCEDURE sp_eliminar_universidad
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE universidad SET activo = 0 WHERE id = @Id AND activo = 1;
END;
GO


-- ==========================================
-- SPs para linea_investigacion (ID es IDENTITY)
-- ==========================================
CREATE PROCEDURE sp_listar_linea_investigacion
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, nombre AS Nombre, descripcion AS Descripcion, activo 
    FROM linea_investigacion WHERE activo = 1 ORDER BY id;
END;
GO

CREATE PROCEDURE sp_consultar_linea_investigacion
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, nombre AS Nombre, descripcion AS Descripcion, activo 
    FROM linea_investigacion WHERE id = @Id AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_linea_investigacion
    @Nombre VARCHAR(45), @Descripcion VARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO linea_investigacion (nombre, descripcion, activo)
    VALUES (@Nombre, @Descripcion, 1);
    -- Como es IDENTITY, usamos SCOPE_IDENTITY() para devolver la fila insertada
    SELECT id, nombre AS Nombre, descripcion AS Descripcion, activo 
    FROM linea_investigacion WHERE id = SCOPE_IDENTITY();
END;
GO

CREATE PROCEDURE sp_actualizar_linea_investigacion
    @Id INT, @Nombre VARCHAR(45), @Descripcion VARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE linea_investigacion 
    SET nombre = @Nombre, descripcion = @Descripcion
    WHERE id = @Id AND activo = 1;
    SELECT id, nombre AS Nombre, descripcion AS Descripcion, activo 
    FROM linea_investigacion WHERE id = @Id;
END;
GO

CREATE PROCEDURE sp_eliminar_linea_investigacion
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE linea_investigacion SET activo = 0 WHERE id = @Id AND activo = 1;
END;
GO


-- ============================================================
-- PROCEDIMIENTOS ALMACENADOS - TABLAS DE LA V2 (50 SPs)
-- ============================================================

-- ==========================================
-- SPs para docente
-- ==========================================
CREATE PROCEDURE sp_listar_docente
AS
BEGIN
    SET NOCOUNT ON;
    SELECT cedula AS Cedula, nombres AS Nombres, apellidos AS Apellidos, genero AS Genero, cargo AS Cargo,
           fecha_nacimiento AS FechaNacimiento, correo AS Correo, telefono AS Telefono, url_cvlac AS UrlCvlac,
           fecha_actualizacion AS FechaActualizacion, escalafon AS Escalafon, perfil AS Perfil,
           cat_minciencia AS CatMinciencia, conv_minciencia AS ConvMinciencia, nacionalidaad AS Nacionalidaad,
           linea_investigacion_principal AS LineaInvestigacionPrincipal, activo
    FROM docente WHERE activo = 1 ORDER BY cedula;
END;
GO

CREATE PROCEDURE sp_consultar_docente
    @Cedula INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT cedula AS Cedula, nombres AS Nombres, apellidos AS Apellidos, genero AS Genero, cargo AS Cargo,
           fecha_nacimiento AS FechaNacimiento, correo AS Correo, telefono AS Telefono, url_cvlac AS UrlCvlac,
           fecha_actualizacion AS FechaActualizacion, escalafon AS Escalafon, perfil AS Perfil,
           cat_minciencia AS CatMinciencia, conv_minciencia AS ConvMinciencia, nacionalidaad AS Nacionalidaad,
           linea_investigacion_principal AS LineaInvestigacionPrincipal, activo
    FROM docente WHERE cedula = @Cedula AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_docente
    @Cedula INT, @Nombres VARCHAR(60), @Apellidos VARCHAR(60), @Genero VARCHAR(12), @Cargo VARCHAR(30),
    @FechaNacimiento DATE, @Correo VARCHAR(70), @Telefono VARCHAR(20), @UrlCvlac VARCHAR(128),
    @FechaActualizacion DATE, @Escalafon VARCHAR(45), @Perfil VARCHAR(MAX), @CatMinciencia VARCHAR(45),
    @ConvMinciencia VARCHAR(45), @Nacionalidaad VARCHAR(45), @LineaInvestigacionPrincipal INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO docente (cedula, nombres, apellidos, genero, cargo, fecha_nacimiento, correo, telefono, url_cvlac, fecha_actualizacion, escalafon, perfil, cat_minciencia, conv_minciencia, nacionalidaad, linea_investigacion_principal, activo)
    VALUES (@Cedula, @Nombres, @Apellidos, @Genero, @Cargo, @FechaNacimiento, @Correo, @Telefono, @UrlCvlac, @FechaActualizacion, @Escalafon, @Perfil, @CatMinciencia, @ConvMinciencia, @Nacionalidaad, @LineaInvestigacionPrincipal, 1);
    SELECT * FROM docente WHERE cedula = @Cedula;
END;
GO

CREATE PROCEDURE sp_actualizar_docente
    @Cedula INT, @Nombres VARCHAR(60), @Apellidos VARCHAR(60), @Genero VARCHAR(12), @Cargo VARCHAR(30),
    @FechaNacimiento DATE, @Correo VARCHAR(70), @Telefono VARCHAR(20), @UrlCvlac VARCHAR(128),
    @FechaActualizacion DATE, @Escalafon VARCHAR(45), @Perfil VARCHAR(MAX), @CatMinciencia VARCHAR(45),
    @ConvMinciencia VARCHAR(45), @Nacionalidaad VARCHAR(45), @LineaInvestigacionPrincipal INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE docente SET nombres=@Nombres, apellidos=@Apellidos, genero=@Genero, cargo=@Cargo, fecha_nacimiento=@FechaNacimiento, correo=@Correo, telefono=@Telefono, url_cvlac=@UrlCvlac, fecha_actualizacion=@FechaActualizacion, escalafon=@Escalafon, perfil=@Perfil, cat_minciencia=@CatMinciencia, conv_minciencia=@ConvMinciencia, nacionalidaad=@Nacionalidaad, linea_investigacion_principal=@LineaInvestigacionPrincipal
    WHERE cedula = @Cedula AND activo = 1;
    SELECT * FROM docente WHERE cedula = @Cedula;
END;
GO

CREATE PROCEDURE sp_eliminar_docente
    @Cedula INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE docente SET activo = 0 WHERE cedula = @Cedula AND activo = 1;
END;
GO

-- ==========================================
-- SPs para grupo_investigacion (Usa 'grupo' para abreviar)
-- ==========================================
CREATE PROCEDURE sp_listar_grupo
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id AS Id, nombre AS Nombre, url_gruplac AS UrlGruplac, categoria AS Categoria, convocatoria AS Convocatoria, fecha_fundacion AS FechaFundacion, universidsad AS Universidsad, interno AS Interno, ambito AS Ambito, total_semilleros AS TotalSemilleros, activo
    FROM grupo_investigacion WHERE activo = 1 ORDER BY id;
END;
GO

CREATE PROCEDURE sp_consultar_grupo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id AS Id, nombre AS Nombre, url_gruplac AS UrlGruplac, categoria AS Categoria, convocatoria AS Convocatoria, fecha_fundacion AS FechaFundacion, universidsad AS Universidsad, interno AS Interno, ambito AS Ambito, total_semilleros AS TotalSemilleros, activo
    FROM grupo_investigacion WHERE id = @Id AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_grupo
    @Id INT, @Nombre VARCHAR(60), @UrlGruplac VARCHAR(128), @Categoria VARCHAR(10), @Convocatoria VARCHAR(10), @FechaFundacion DATE, @Universidsad INT, @Interno TINYINT, @Ambito VARCHAR(45)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO grupo_investigacion (id, nombre, url_gruplac, categoria, convocatoria, fecha_fundacion, universidsad, interno, ambito, activo, total_semilleros)
    VALUES (@Id, @Nombre, @UrlGruplac, @Categoria, @Convocatoria, @FechaFundacion, @Universidsad, @Interno, @Ambito, 1, 0);
    SELECT * FROM grupo_investigacion WHERE id = @Id;
END;
GO

CREATE PROCEDURE sp_actualizar_grupo
    @Id INT, @Nombre VARCHAR(60), @UrlGruplac VARCHAR(128), @Categoria VARCHAR(10), @Convocatoria VARCHAR(10), @FechaFundacion DATE, @Universidsad INT, @Interno TINYINT, @Ambito VARCHAR(45)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE grupo_investigacion SET nombre=@Nombre, url_gruplac=@UrlGruplac, categoria=@Categoria, convocatoria=@Convocatoria, fecha_fundacion=@FechaFundacion, universidsad=@Universidsad, interno=@Interno, ambito=@Ambito
    WHERE id = @Id AND activo = 1;
    SELECT * FROM grupo_investigacion WHERE id = @Id;
END;
GO

CREATE PROCEDURE sp_eliminar_grupo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE grupo_investigacion SET activo = 0 WHERE id = @Id AND activo = 1;
END;
GO

-- ==========================================
-- SPs para semillero
-- ==========================================
CREATE PROCEDURE sp_listar_semillero
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id AS Id, nombre AS Nombre, fecha_fundacion AS FechaFundacion, grupo_investigacion AS GrupoInvestigacion, activo
    FROM semillero WHERE activo = 1 ORDER BY id;
END;
GO

CREATE PROCEDURE sp_consultar_semillero
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id AS Id, nombre AS Nombre, fecha_fundacion AS FechaFundacion, grupo_investigacion AS GrupoInvestigacion, activo
    FROM semillero WHERE id = @Id AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_semillero
    @Id INT, @Nombre VARCHAR(60), @FechaFundacion DATE, @GrupoInvestigacion INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO semillero (id, nombre, fecha_fundacion, grupo_investigacion, activo)
    VALUES (@Id, @Nombre, @FechaFundacion, @GrupoInvestigacion, 1);
    SELECT * FROM semillero WHERE id = @Id;
END;
GO

CREATE PROCEDURE sp_actualizar_semillero
    @Id INT, @Nombre VARCHAR(60), @FechaFundacion DATE, @GrupoInvestigacion INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE semillero SET nombre=@Nombre, fecha_fundacion=@FechaFundacion, grupo_investigacion=@GrupoInvestigacion
    WHERE id = @Id AND activo = 1;
    SELECT * FROM semillero WHERE id = @Id;
END;
GO

CREATE PROCEDURE sp_eliminar_semillero
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE semillero SET activo = 0 WHERE id = @Id AND activo = 1;
END;
GO

-- ==========================================
-- SPs para participa_grupo
-- ==========================================
CREATE PROCEDURE sp_listar_participa_grupo
AS
BEGIN
    SET NOCOUNT ON;
    SELECT docente_cedula AS DocenteCedula, grupo_investigacion_id AS GrupoInvestigacionId, rol AS Rol, fecha_inicio AS FechaInicio, fecha_fin AS FechaFin, activo
    FROM participa_grupo WHERE activo = 1;
END;
GO

CREATE PROCEDURE sp_consultar_participa_grupo
    @DocenteCedula INT, @GrupoInvestigacionId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT docente_cedula AS DocenteCedula, grupo_investigacion_id AS GrupoInvestigacionId, rol AS Rol, fecha_inicio AS FechaInicio, fecha_fin AS FechaFin, activo
    FROM participa_grupo WHERE docente_cedula = @DocenteCedula AND grupo_investigacion_id = @GrupoInvestigacionId AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_participa_grupo
    @DocenteCedula INT, @GrupoInvestigacionId INT, @Rol VARCHAR(15), @FechaInicio DATE, @FechaFin DATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO participa_grupo (docente_cedula, grupo_investigacion_id, rol, fecha_inicio, fecha_fin, activo)
    VALUES (@DocenteCedula, @GrupoInvestigacionId, @Rol, @FechaInicio, @FechaFin, 1);
    SELECT * FROM participa_grupo WHERE docente_cedula = @DocenteCedula AND grupo_investigacion_id = @GrupoInvestigacionId;
END;
GO

CREATE PROCEDURE sp_actualizar_participa_grupo
    @DocenteCedula INT, @GrupoInvestigacionId INT, @Rol VARCHAR(15), @FechaInicio DATE, @FechaFin DATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE participa_grupo SET rol=@Rol, fecha_inicio=@FechaInicio, fecha_fin=@FechaFin
    WHERE docente_cedula = @DocenteCedula AND grupo_investigacion_id = @GrupoInvestigacionId AND activo = 1;
    SELECT * FROM participa_grupo WHERE docente_cedula = @DocenteCedula AND grupo_investigacion_id = @GrupoInvestigacionId;
END;
GO

CREATE PROCEDURE sp_eliminar_participa_grupo
    @DocenteCedula INT, @GrupoInvestigacionId INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE participa_grupo SET activo = 0 WHERE docente_cedula = @DocenteCedula AND grupo_investigacion_id = @GrupoInvestigacionId AND activo = 1;
END;
GO

-- ==========================================
-- SPs para participa_semillero
-- ==========================================
CREATE PROCEDURE sp_listar_participa_semillero
AS
BEGIN
    SET NOCOUNT ON;
    SELECT docente AS Docente, semillero AS Semillero, rol AS Rol, fecha_inicio AS FechaInicio, fecha_fin AS FechaFin, activo
    FROM participa_semillero WHERE activo = 1;
END;
GO

CREATE PROCEDURE sp_consultar_participa_semillero
    @Docente INT, @Semillero INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT docente AS Docente, semillero AS Semillero, rol AS Rol, fecha_inicio AS FechaInicio, fecha_fin AS FechaFin, activo
    FROM participa_semillero WHERE docente = @Docente AND semillero = @Semillero AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_participa_semillero
    @Docente INT, @Semillero INT, @Rol VARCHAR(15), @FechaInicio DATE, @FechaFin DATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO participa_semillero (docente, semillero, rol, fecha_inicio, fecha_fin, activo)
    VALUES (@Docente, @Semillero, @Rol, @FechaInicio, @FechaFin, 1);
    SELECT * FROM participa_semillero WHERE docente = @Docente AND semillero = @Semillero;
END;
GO

CREATE PROCEDURE sp_actualizar_participa_semillero
    @Docente INT, @Semillero INT, @Rol VARCHAR(15), @FechaInicio DATE, @FechaFin DATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE participa_semillero SET rol=@Rol, fecha_inicio=@FechaInicio, fecha_fin=@FechaFin
    WHERE docente = @Docente AND semillero = @Semillero AND activo = 1;
    SELECT * FROM participa_semillero WHERE docente = @Docente AND semillero = @Semillero;
END;
GO

CREATE PROCEDURE sp_eliminar_participa_semillero
    @Docente INT, @Semillero INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE participa_semillero SET activo = 0 WHERE docente = @Docente AND semillero = @Semillero AND activo = 1;
END;
GO

-- ==========================================
-- SPs para grupo_linea
-- ==========================================
CREATE PROCEDURE sp_listar_grupo_linea
AS
BEGIN
    SET NOCOUNT ON;
    SELECT grupo_investigacion AS GrupoInvestigacion, linea_investigacion AS LineaInvestigacion, activo
    FROM grupo_linea WHERE activo = 1;
END;
GO

CREATE PROCEDURE sp_consultar_grupo_linea
    @GrupoInvestigacion INT, @LineaInvestigacion INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT grupo_investigacion AS GrupoInvestigacion, linea_investigacion AS LineaInvestigacion, activo
    FROM grupo_linea WHERE grupo_investigacion = @GrupoInvestigacion AND linea_investigacion = @LineaInvestigacion AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_grupo_linea
    @GrupoInvestigacion INT, @LineaInvestigacion INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO grupo_linea (grupo_investigacion, linea_investigacion, activo)
    VALUES (@GrupoInvestigacion, @LineaInvestigacion, 1);
    SELECT * FROM grupo_linea WHERE grupo_investigacion = @GrupoInvestigacion AND linea_investigacion = @LineaInvestigacion;
END;
GO

CREATE PROCEDURE sp_actualizar_grupo_linea
    @GrupoInvestigacion INT, @LineaInvestigacion INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE grupo_linea SET activo = 1 WHERE grupo_investigacion = @GrupoInvestigacion AND linea_investigacion = @LineaInvestigacion;
    SELECT * FROM grupo_linea WHERE grupo_investigacion = @GrupoInvestigacion AND linea_investigacion = @LineaInvestigacion;
END;
GO

CREATE PROCEDURE sp_eliminar_grupo_linea
    @GrupoInvestigacion INT, @LineaInvestigacion INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE grupo_linea SET activo = 0 WHERE grupo_investigacion = @GrupoInvestigacion AND linea_investigacion = @LineaInvestigacion AND activo = 1;
END;
GO

-- ==========================================
-- SPs para semillero_linea
-- ==========================================
CREATE PROCEDURE sp_listar_semillero_linea
AS
BEGIN
    SET NOCOUNT ON;
    SELECT semillero AS Semillero, linea_investigacion AS LineaInvestigacion, activo
    FROM semillero_linea WHERE activo = 1;
END;
GO

CREATE PROCEDURE sp_consultar_semillero_linea
    @Semillero INT, @LineaInvestigacion INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT semillero AS Semillero, linea_investigacion AS LineaInvestigacion, activo
    FROM semillero_linea WHERE semillero = @Semillero AND linea_investigacion = @LineaInvestigacion AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_semillero_linea
    @Semillero INT, @LineaInvestigacion INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO semillero_linea (semillero, linea_investigacion, activo)
    VALUES (@Semillero, @LineaInvestigacion, 1);
    SELECT * FROM semillero_linea WHERE semillero = @Semillero AND linea_investigacion = @LineaInvestigacion;
END;
GO

CREATE PROCEDURE sp_actualizar_semillero_linea
    @Semillero INT, @LineaInvestigacion INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE semillero_linea SET activo = 1 WHERE semillero = @Semillero AND linea_investigacion = @LineaInvestigacion;
    SELECT * FROM semillero_linea WHERE semillero = @Semillero AND linea_investigacion = @LineaInvestigacion;
END;
GO

CREATE PROCEDURE sp_eliminar_semillero_linea
    @Semillero INT, @LineaInvestigacion INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE semillero_linea SET activo = 0 WHERE semillero = @Semillero AND linea_investigacion = @LineaInvestigacion AND activo = 1;
END;
GO

-- ==========================================
-- SPs para ac_linea
-- ==========================================
CREATE PROCEDURE sp_listar_ac_linea
AS
BEGIN
    SET NOCOUNT ON;
    SELECT linea_investigacion AS LineaInvestigacion, area_conocimiento AS AreaConocimiento, activo
    FROM ac_linea WHERE activo = 1;
END;
GO

CREATE PROCEDURE sp_consultar_ac_linea
    @LineaInvestigacion INT, @AreaConocimiento VARCHAR(6)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT linea_investigacion AS LineaInvestigacion, area_conocimiento AS AreaConocimiento, activo
    FROM ac_linea WHERE linea_investigacion = @LineaInvestigacion AND area_conocimiento = @AreaConocimiento AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_ac_linea
    @LineaInvestigacion INT, @AreaConocimiento VARCHAR(6)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO ac_linea (linea_investigacion, area_conocimiento, activo)
    VALUES (@LineaInvestigacion, @AreaConocimiento, 1);
    SELECT * FROM ac_linea WHERE linea_investigacion = @LineaInvestigacion AND area_conocimiento = @AreaConocimiento;
END;
GO

CREATE PROCEDURE sp_actualizar_ac_linea
    @LineaInvestigacion INT, @AreaConocimiento VARCHAR(6)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE ac_linea SET activo = 1 WHERE linea_investigacion = @LineaInvestigacion AND area_conocimiento = @AreaConocimiento;
    SELECT * FROM ac_linea WHERE linea_investigacion = @LineaInvestigacion AND area_conocimiento = @AreaConocimiento;
END;
GO

CREATE PROCEDURE sp_eliminar_ac_linea
    @LineaInvestigacion INT, @AreaConocimiento VARCHAR(6)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE ac_linea SET activo = 0 WHERE linea_investigacion = @LineaInvestigacion AND area_conocimiento = @AreaConocimiento AND activo = 1;
END;
GO

-- ==========================================
-- SPs para ods_linea
-- ==========================================
CREATE PROCEDURE sp_listar_ods_linea
AS
BEGIN
    SET NOCOUNT ON;
    SELECT linea_investigacion AS LineaInvestigacion, ods AS Ods, activo
    FROM ods_linea WHERE activo = 1;
END;
GO

CREATE PROCEDURE sp_consultar_ods_linea
    @LineaInvestigacion INT, @Ods INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT linea_investigacion AS LineaInvestigacion, ods AS Ods, activo
    FROM ods_linea WHERE linea_investigacion = @LineaInvestigacion AND ods = @Ods AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_ods_linea
    @LineaInvestigacion INT, @Ods INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO ods_linea (linea_investigacion, ods, activo)
    VALUES (@LineaInvestigacion, @Ods, 1);
    SELECT * FROM ods_linea WHERE linea_investigacion = @LineaInvestigacion AND ods = @Ods;
END;
GO

CREATE PROCEDURE sp_actualizar_ods_linea
    @LineaInvestigacion INT, @Ods INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE ods_linea SET activo = 1 WHERE linea_investigacion = @LineaInvestigacion AND ods = @Ods;
    SELECT * FROM ods_linea WHERE linea_investigacion = @LineaInvestigacion AND ods = @Ods;
END;
GO

CREATE PROCEDURE sp_eliminar_ods_linea
    @LineaInvestigacion INT, @Ods INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE ods_linea SET activo = 0 WHERE linea_investigacion = @LineaInvestigacion AND ods = @Ods AND activo = 1;
END;
GO

-- ==========================================
-- SPs para aa_linea
-- ==========================================
CREATE PROCEDURE sp_listar_aa_linea
AS
BEGIN
    SET NOCOUNT ON;
    SELECT area_aplicacion AS AreaAplicacion, linea_investigacion AS LineaInvestigacion, activo
    FROM aa_linea WHERE activo = 1;
END;
GO

CREATE PROCEDURE sp_consultar_aa_linea
    @AreaAplicacion INT, @LineaInvestigacion INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT area_aplicacion AS AreaAplicacion, linea_investigacion AS LineaInvestigacion, activo
    FROM aa_linea WHERE area_aplicacion = @AreaAplicacion AND linea_investigacion = @LineaInvestigacion AND activo = 1;
END;
GO

CREATE PROCEDURE sp_crear_aa_linea
    @AreaAplicacion INT, @LineaInvestigacion INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO aa_linea (area_aplicacion, linea_investigacion, activo)
    VALUES (@AreaAplicacion, @LineaInvestigacion, 1);
    SELECT * FROM aa_linea WHERE area_aplicacion = @AreaAplicacion AND linea_investigacion = @LineaInvestigacion;
END;
GO

CREATE PROCEDURE sp_actualizar_aa_linea
    @AreaAplicacion INT, @LineaInvestigacion INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE aa_linea SET activo = 1 WHERE area_aplicacion = @AreaAplicacion AND linea_investigacion = @LineaInvestigacion;
    SELECT * FROM aa_linea WHERE area_aplicacion = @AreaAplicacion AND linea_investigacion = @LineaInvestigacion;
END;
GO

CREATE PROCEDURE sp_eliminar_aa_linea
    @AreaAplicacion INT, @LineaInvestigacion INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE aa_linea SET activo = 0 WHERE area_aplicacion = @AreaAplicacion AND linea_investigacion = @LineaInvestigacion AND activo = 1;
END;
GO


-- ============================================================
-- PROCEDIMIENTOS ALMACENADOS - V3 (Seguridad y Permisos)
-- ============================================================

-- ============================================================
-- CRUD SPs PARA TABLAS DE SEGURIDAD (v3)
-- ============================================================

-- 1. CRUD de USUARIOS
CREATE PROCEDURE sp_listar_usuarios
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, username, email, nombre_completo, activo FROM usuario ORDER BY id;
END;
GO

CREATE PROCEDURE sp_crear_usuario
    @Username VARCHAR(100), @Password VARCHAR(255), @Email VARCHAR(150), @NombreCompleto VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO usuario (username, password, email, nombre_completo, activo)
    VALUES (@Username, @Password, @Email, @NombreCompleto, 1);
    SELECT * FROM usuario WHERE id = SCOPE_IDENTITY();
END;
GO

CREATE PROCEDURE sp_actualizar_usuario
    @Id INT, @Password VARCHAR(255), @NombreCompleto VARCHAR(200), @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE usuario 
    SET password = COALESCE(NULLIF(@Password, ''), password), 
        nombre_completo = @NombreCompleto, 
        activo = @Activo
    WHERE id = @Id;
END;
GO

CREATE PROCEDURE sp_eliminar_usuario
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE usuario SET activo = 0 WHERE id = @Id;
END;
GO

-- 2. CRUD de ROLES
CREATE PROCEDURE sp_listar_roles
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, nombre, descripcion, activo FROM rol ORDER BY id;
END;
GO

CREATE PROCEDURE sp_crear_rol
    @Nombre VARCHAR(100), @Descripcion VARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO rol (nombre, descripcion) VALUES (@Nombre, @Descripcion);
    SELECT * FROM rol WHERE id = SCOPE_IDENTITY();
END;
GO
CREATE PROCEDURE sp_actualizar_rol
    @Id INT, @Nombre VARCHAR(100), @Descripcion VARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE rol 
    SET nombre = @Nombre, descripcion = @Descripcion 
    WHERE id = @Id;
END;
GO

CREATE PROCEDURE sp_eliminar_rol
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE rol SET activo = 0 WHERE id = @Id;
END;
GO


-- 1. SP para el Login (Validar usuario)
CREATE PROCEDURE sp_login_usuario
    @Email VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.id, u.email, u.password, u.nombre_completo, r.nombre AS Rol
    FROM usuario u
    LEFT JOIN rol_usuario ru ON u.id = ru.usuario_id
    LEFT JOIN rol r ON ru.rol_id = r.id
    WHERE u.email = @Email AND u.activo = 1;
END;
GO

CREATE PROCEDURE sp_verificar_acceso_ruta
    @Email VARCHAR(150),
    @NombreRuta VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (
        SELECT 1
        FROM usuario u
        INNER JOIN rol_usuario ru ON u.id = ru.usuario_id
        INNER JOIN rutarol rr ON ru.rol_id = rr.rol_id
        INNER JOIN ruta r ON rr.ruta_id = r.id
        WHERE u.email = @Email 
          AND r.nombre = @NombreRuta 
          AND u.activo = 1
    )
        SELECT CAST(1 AS BIT) AS TieneAcceso;
    ELSE
        SELECT CAST(0 AS BIT) AS TieneAcceso;
END;
GO

-- 3. SP para listar los permisos del usuario (Para el menú de Blazor)
CREATE PROCEDURE sp_listar_permisos_usuario
    @Email VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.nombre
    FROM usuario u
    INNER JOIN rol_usuario ru ON u.id = ru.usuario_id
    INNER JOIN rutarol rr ON ru.rol_id = rr.rol_id
    INNER JOIN ruta r ON rr.ruta_id = r.id
    WHERE u.email = @Email AND u.activo = 1;
END;
GO

-- 4. SP para sembrar las rutas (Opcional, para hacerlo desde código)
CREATE PROCEDURE sp_listar_rutas
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, nombre, descripcion FROM ruta ORDER BY id;
END;
GO

-- ============================================================
-- CRUD SPs PARA RUTA Y RUTAROL (v3)
-- ============================================================

-- 1. CRUD de RUTA
CREATE PROCEDURE sp_crear_ruta
    @Nombre VARCHAR(100), @Descripcion VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO ruta (nombre, descripcion) VALUES (@Nombre, @Descripcion);
    SELECT * FROM ruta WHERE id = SCOPE_IDENTITY();
END;
GO

CREATE PROCEDURE sp_eliminar_ruta
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM ruta WHERE id = @Id; -- Borrado físico porque es un catálogo maestro
END;
GO

-- 2. CRUD de RUTAROL
CREATE PROCEDURE sp_listar_rutarol
AS
BEGIN
    SET NOCOUNT ON;
    SELECT rr.ruta_id, r.nombre AS ruta, rr.rol_id, ro.nombre AS rol
    FROM rutarol rr
    INNER JOIN ruta r ON rr.ruta_id = r.id
    INNER JOIN rol ro ON rr.rol_id = ro.id;
END;
GO

CREATE PROCEDURE sp_crear_rutarol
    @RutaId INT, @RolId INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO rutarol (ruta_id, rol_id) VALUES (@RutaId, @RolId);
END;
GO

CREATE PROCEDURE sp_eliminar_rutarol
    @RutaId INT, @RolId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM rutarol WHERE ruta_id = @RutaId AND rol_id = @RolId;
END;
GO

USE investigacion_local;
GO

CREATE OR ALTER PROCEDURE sp_listar_usuarios_con_roles
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.id, 
           u.username, 
           u.email, 
           u.nombre_completo, 
           u.activo,
           -- EL FIX: Le ponemos el alias AS RolesTexto para que Dapper lo mapee
           CAST(ISNULL(STUFF((SELECT ', ' + r.nombre 
                         FROM rol_usuario ru 
                         INNER JOIN rol r ON ru.rol_id = r.id 
                         WHERE ru.usuario_id = u.id 
                         FOR XML PATH('')), 1, 2, ''), '') AS NVARCHAR(MAX)) AS RolesTexto
    FROM usuario u
    ORDER BY u.id;
END;
GO

-- Asignar un rol a un usuario
CREATE PROCEDURE sp_asignar_rol_usuario
    @UsuarioId INT, @RolId INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM rol_usuario WHERE usuario_id = @UsuarioId AND rol_id = @RolId)
    BEGIN
        INSERT INTO rol_usuario (usuario_id, rol_id) VALUES (@UsuarioId, @RolId);
    END
END;
GO

-- Eliminar un rol a un usuario (por si se equivocan)
CREATE PROCEDURE sp_eliminar_rol_usuario
    @UsuarioId INT, @RolId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM rol_usuario WHERE usuario_id = @UsuarioId AND rol_id = @RolId;
END;
GO





USE investigacion_local;
GO

-- ============================================================
-- 1. LÍNEAS DE INVESTIGACIÓN (Se generan IDs 1, 2 y 3)
-- ============================================================
INSERT INTO linea_investigacion (nombre, descripcion) VALUES 
('Inteligencia Artificial', 'Estudio de agentes inteligentes y aprendizaje automático'),
('Ingeniería de Software', 'Metodologías, arquitecturas y calidad del software'),
('Ciencia de Datos', 'Análisis avanzado de datos y estadística aplicada');
GO

-- ============================================================
-- 2. TÉRMINOS CLAVE
-- ============================================================
INSERT INTO termino_clave (termino, termino_ingles) VALUES 
('IA', 'Artificial Intelligence'),
('Machine Learning', 'Machine Learning'),
('Big Data', 'Big Data'),
('Desarrollo Web', 'Web Development');
GO

-- ============================================================
-- 3. DOCENTES (2 docentes, uno en IA y otro en Software)
-- ============================================================
INSERT INTO docente (
    cedula, nombres, apellidos, genero, cargo, fecha_nacimiento, 
    correo, telefono, url_cvlac, fecha_actualizacion, escalafon, 
    perfil, cat_minciencia, conv_minciencia, nacionalidaad, linea_investigacion_principal
) VALUES 
(1010, 'Ana', 'Gómez', 'F', 'Titular', '1980-01-01', 'ana@correo.com', '3001234567', 'http://cvlac/ana', '2024-01-01', 'Titular', 'Investigadora en IA', 'Senior', '2023', 'Colombiana', 1),
(1020, 'Carlos', 'Pérez', 'M', 'Asociado', '1985-05-05', 'carlos@correo.com', '3007654321', 'http://cvlac/carlos', '2024-01-01', 'Asociado', 'Investigador en Software', 'Junior', '2023', 'Colombiano', 2);
GO

-- ============================================================
-- 4. GRUPOS DE INVESTIGACIÓN (2 grupos)
-- ============================================================
INSERT INTO grupo_investigacion (
    id, nombre, url_gruplac, categoria, convocatoria, fecha_fundacion, universidsad, interno, ambito
) VALUES 
(1, 'GIIA - Grupo de IA', 'http://grupLAC/giia', 'A1', '2023', '2020-01-01', 1, 1, 'Nacional'),
(2, 'GIDSW - Grupo de Software', 'http://grupLAC/gidsw', 'B', '2023', '2021-01-01', 1, 1, 'Institucional');
GO

-- ============================================================
-- 5. SEMILLEROS (2 semilleros en el grupo 1, 1 en el grupo 2)
-- ============================================================
INSERT INTO semillero (id, nombre, fecha_fundacion, grupo_investigacion) VALUES 
(1, 'Semillero de IA', '2023-01-01', 1),
(2, 'Semillero de Robótica', '2023-02-01', 1),
(3, 'Semillero de Calidad de Software', '2023-03-01', 2);
GO
-- NOTA: Al insertar estos semilleros, el trigger debería actualizar 
-- automáticamente el total_semilleros de los grupos.

-- ============================================================
-- 6. TABLAS PUENTE (Relaciones)
-- ============================================================

-- Participa en Grupo (Docentes y Grupos)
INSERT INTO participa_grupo (docente_cedula, grupo_investigacion_id, rol, fecha_inicio) VALUES 
(1010, 1, 'Líder', '2023-01-01'),
(1020, 1, 'Investigador', '2023-01-01'),
(1020, 2, 'Líder', '2023-01-01');

-- Participa en Semillero (Docentes y Semilleros)
INSERT INTO participa_semillero (docente, semillero, rol, fecha_inicio) VALUES 
(1010, 1, 'Tutor', '2023-01-01'),
(1020, 3, 'Tutor', '2023-03-01');

-- Grupo - Línea
INSERT INTO grupo_linea (grupo_investigacion, linea_investigacion) VALUES 
(1, 1), -- GIIA -> IA
(2, 2), -- GIDSW -> Software
(1, 3); -- GIIA -> Ciencia de Datos

-- Semillero - Línea
INSERT INTO semillero_linea (semillero, linea_investigacion) VALUES 
(1, 1), -- Semillero IA -> IA
(3, 2); -- Semillero Calidad -> Software

-- Área Conocimiento - Línea (OJO: El código del área es String)
INSERT INTO ac_linea (linea_investigacion, area_conocimiento) VALUES 
(1, '1A01'), -- IA -> Matemáticas puras
(1, '1B01'), -- IA -> Computación
(2, '1B01'); -- Software -> Computación

-- ODS - Línea
INSERT INTO ods_linea (linea_investigacion, ods) VALUES 
(1, 9), -- IA -> Industria e Innovación
(3, 4); -- Ciencia de Datos -> Educación de calidad

-- Área Aplicación - Línea
INSERT INTO aa_linea (area_aplicacion, linea_investigacion) VALUES 
(16, 1), -- IA -> Educación
(10, 2); -- Software -> Información y comunicaciones
GO

-- ============================================================
-- DATOS DE PRUEBA V3: Rutas, Roles, Usuarios y Permisos
-- ============================================================

-- Insertar las rutas (Interfaces)
INSERT INTO ruta (nombre, descripcion) VALUES 
('interfaz.inicio', 'Pantalla de inicio'),
('interfaz.areas-conocimiento', 'Catálogo de áreas'),
('interfaz.ods', 'Catálogo de ODS'),
('interfaz.areas-aplicacion', 'Catálogo de áreas de aplicación'),
('interfaz.terminos-clave', 'Catálogo de términos'),
('interfaz.universidades', 'Catálogo de universidades'),
('interfaz.lineas-investigacion', 'Catálogo de líneas'),
('interfaz.docentes', 'Gestión de docentes'),
('interfaz.grupos', 'Gestión de grupos'),
('interfaz.semilleros', 'Gestión de semilleros'),
('interfaz.participa-grupo', 'Tabla puente docente-grupo'),
('interfaz.grupo-linea', 'Tabla puente grupo-línea'),
('interfaz.participa-semillero', 'Tabla puente docente-semillero'),
('interfaz.semillero-linea', 'Tabla puente semillero-línea'),
('interfaz.ac-linea', 'Tabla puente área-línea'),
('interfaz.ods-linea', 'Tabla puente ODS-línea'),
('interfaz.aa-linea', 'Tabla puente área aplicación-línea'),
('interfaz.usuarios', 'Gestión de usuarios'),    -- NUEVA
('interfaz.roles', 'Gestión de roles');          -- NUEVA

-- Insertar los roles
INSERT INTO rol (nombre, descripcion) VALUES 
('Administrador', 'Acceso total'),
('Docente', 'Acceso a docentes, grupos y semilleros'),
('Estudiante', 'Acceso de lectura a catálogos');

-- Insertar los usuarios con hash de BCrypt (contraseña: admin123, docente123, estudiante123)
INSERT INTO usuario (username, email, password, nombre_completo) VALUES 
('admin', 'admin@correo.com', '$2a$12$PJf6LIuW8uL9q9hK0LsG0ebvUll.eLcJgg6lmTIPVk84p0fwD0T5u', 'Administrador'),
('docente', 'docente@correo.com', '$2a$12$z.0A4ZGUr8.oBDAi3kfVdODUbngFvcA27Bl4vxh0XdgPVgKrL83me', 'Docente de Prueba'),
('estudiante', 'estudiante@correo.com', '$2a$12$JCoLwUn3kJuZX4KFtwUdAOoHSgAKDBhFUh1wUbKW8Bzh9Q1GNJKoW', 'Estudiante de Prueba');
go
-- Asignar roles a los usuarios (usando el ID autogenerado)
INSERT INTO rol_usuario (usuario_id, rol_id) VALUES 
((SELECT id FROM usuario WHERE email = 'admin@correo.com'), 1), -- admin -> Administrador
((SELECT id FROM usuario WHERE email = 'docente@correo.com'), 2), -- docente -> Docente
((SELECT id FROM usuario WHERE email = 'estudiante@correo.com'), 3); -- estudiante -> Estudiante

-- Asignar permisos a los roles
-- Administrador (rol 1): todas las rutas (del 1 al 19)
INSERT INTO rutarol (ruta_id, rol_id) SELECT id, 1 FROM ruta;

-- Docente (rol 2): inicio, docentes, grupos, semilleros y puentes (IDs: 1, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17)
INSERT INTO rutarol (ruta_id, rol_id) VALUES (1, 2), (8, 2), (9, 2), (10, 2), (11, 2), (12, 2), (13, 2), (14, 2), (15, 2), (16, 2), (17, 2);

-- Estudiante (rol 3): inicio y catálogos básicos (IDs: 1, 2, 3, 4, 5, 6, 7)
INSERT INTO rutarol (ruta_id, rol_id) VALUES (1, 3), (2, 3), (3, 3), (4, 3), (5, 3), (6, 3), (7, 3);
GO