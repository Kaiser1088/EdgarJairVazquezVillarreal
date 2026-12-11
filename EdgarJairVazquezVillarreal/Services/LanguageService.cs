using System;
using System.Collections.Generic;

namespace EdgarJairVazquezVillarreal.Services
{
    public class LanguageService
    {
        public bool IsSpanish { get; private set; } = true;

        public event Action? OnLanguageChanged;

        public void ToggleLanguage()
        {
            IsSpanish = !IsSpanish;
            OnLanguageChanged?.Invoke();
        }

        public string Get(string key) =>
            _d.TryGetValue(key, out var t) ? (IsSpanish ? t.ES : t.EN) : key;

        // ──────────────────────────────────────────────────────────────────────
        // DICCIONARIO BILINGÜE
        // Convención de prefijos:
        //   Nav*      → NavMenu / global
        //   Home*     → Página "Inicio"
        //   About*    → Página "Sobre mí" (el detalle vive en About.razor)
        //   Proj*     → Página "Proyectos"
        //   Exp*      → Página "Experiencia"
        //   Contact*  → Página "Contacto"
        // ──────────────────────────────────────────────────────────────────────
        private readonly Dictionary<string, (string ES, string EN)> _d = new()
        {
            // ══════════════════════════════════════════
            //  NAVEGACIÓN / GLOBAL
            // ══════════════════════════════════════════
            { "NavHome",        ("Inicio",     "Home")       },
            { "NavAboutMe",     ("Sobre mí",   "About Me")   },
            { "NavProjects",    ("Proyectos",  "Projects")   },
            { "NavExperience",  ("Experiencia","Experience")  },
            { "NavContact",     ("Contacto",   "Contact")    },
            // El CV no se publica en el sitio (el PDF traía el teléfono): se pide por Contacto.
            { "RequestCV",      ("Solicitar CV actualizado", "Request current resume") },
            { "NotFoundTitle",  ("Página no encontrada", "Page not found") },
            { "NotFoundText",
                ("La dirección que buscas no existe o cambió de lugar.",
                 "The page you are looking for doesn't exist or has moved.") },
            { "BackHome",       ("Volver al inicio", "Back to home") },
            { "ViewDocs", ("Ver proyecto", "View project") },

            // ══════════════════════════════════════════
            //  HOME — Inicio
            // ══════════════════════════════════════════
            // Hero. Las frases de HeroRole* se teclean una por una después del ">".
            // Hasta unos 35 caracteres caben en una línea en celular; si son más
            // largas pasan a dos líneas, y eso también funciona.
            { "SiteRole",     ("Ingeniero Mecatrónico", "Mechatronics Engineer") },
            { "HeroGreeting", ("Hola, soy", "Hi, I'm") },
            { "HeroPitch",    ("Ingeniero Mecatrónico", "Mechatronics Engineer") },
            { "HeroRole1", ("integro equipos industriales", "I integrate industrial equipment") },
            { "HeroRole2", ("programo PLC y robots", "I program PLCs and robots") },
            { "HeroRole3", ("desarrollo software en C#", "I develop software in C#") },
            { "HeroRole4", ("diseño tarjetas de control", "I design control boards") },
            { "HeroTagline", ("Trabajo en integración de líneas automotrices y desarrollo software para manufactura. Me gusta entender cómo funciona un equipo, desde sus señales y mecanismos hasta el software que lo controla.", "I work on automotive assembly line integration and develop software for manufacturing. I enjoy understanding how equipment works, from its signals and mechanisms to the software that controls it.") },
            { "ViewProjects",   ("Ver proyectos", "View projects") },

            // Sobre mí: perfil
            { "AboutSubtitle", ("Mi formación, experiencia e intereses profesionales.", "My education, experience and professional interests.") },
            { "BioP1", ("Soy egresado de Ingeniería en Mecatrónica del Instituto Tecnológico de Saltillo, con especialidad en Automatización de Procesos de Manufactura y titulación en trámite. He trabajado en desarrollo de sistemas de control y software para manufactura, y actualmente participo en la integración de líneas de ensamble automotriz.", "I am a Mechatronics Engineering graduate from Instituto Tecnológico de Saltillo, specializing in Manufacturing Process Automation, with degree conferral pending. I have developed control systems and manufacturing software, and currently work on automotive assembly line integration.") },
            { "BioP2", ("Disfruto investigar por qué falla un sistema, comprender el proceso y construir una solución que resulte útil en planta. He diseñado tarjetas electrónicas, programado secuencias de control y desarrollado aplicaciones para trazabilidad, inventarios y operación de equipos. En mis proyectos personales sigo explorando arquitectura de software y automatización de tareas.", "I enjoy investigating why a system fails, understanding the process and building solutions that are useful on the shop floor. I have designed electronic boards, programmed control sequences and developed applications for traceability, inventory and equipment operation. My personal projects let me continue exploring software architecture and task automation.") },
            { "BioGoalLabel", ("Intereses profesionales", "Professional interests") },
            { "BioGoal", ("Quiero profundizar en diseño de controles y participar en proyectos desde su definición técnica hasta la integración en planta, con una visión de coordinación de equipos de ingeniería.", "I want to deepen my controls design expertise and contribute to projects from technical definition through shop-floor integration, with a long-term interest in coordinating engineering teams.") },

            // Proyectos destacados
            { "HomeFeaturedTitle", ("Proyectos destacados",    "Featured projects") },
            { "HomeAllProjects",   ("Ver todos los proyectos", "View all projects") },

            // Idiomas (ficha de Sobre mí)
            { "LanguagesTitle",  ("Idiomas",          "Languages")        },
            { "LangSpanish",     ("Español (nativo)", "Spanish (native)") },
            { "LangEnglish",     ("Inglés (B2)",      "English (B2)")     },

            // Logros y participaciones
            { "RoboticsSkills",        ("Robótica Competitiva",     "Competitive Robotics")          },
            { "TechnologicalInnovation",("Innovación Tecnológica",  "Technological Innovation")      },

            { "RobotBattle2018", ("Robot Battle 2018", "Robot Battle 2018") },
            { "ParticipationWithTeamDynamo",
                ("Participación con equipo Dynamo",
                 "Participation with Team Dynamo") },

            { "RobotCIM", ("Robot CIM 2019", "Robot CIM 2019") },
            { "ParticipationWithTeamDynamoInCategories",
                ("Categorías Combat y Mini-sumo con equipo Dynamo",
                 "Combat and Mini-sumo categories with Team Dynamo") },

            { "StateRoboticsNL", ("Estatal de Robótica NL", "NL State Robotics Championship") },
            { "FirstAndSecondPlaceInSumoAndMinisumo",
                ("1er y 2do lugar en categorías Sumo y Mini-sumo",
                 "1st and 2nd place in Sumo and Mini-sumo categories") },

            { "ParticipationScienceFair2019",
                ("Feria de Ciencias Estatal NL 2019 – proyecto de automatización",
                 "NL State Science Fair 2019 – automation project") },

            { "ParticipationScienceFair2020",
                ("Feria de Ciencias Estatal NL 2020 – proyecto de control embebido",
                 "NL State Science Fair 2020 – embedded control project") },

            // ══════════════════════════════════════════
            //  PROJECTS — Proyectos
            // ══════════════════════════════════════════
            { "ProjectsTitle", ("Proyectos", "Projects") },
            { "ProjAcademicTitle",
                ("Proyectos Académicos Destacados",
                 "Featured Academic Projects") },

            // EsmeraldaPoint
            { "ProjEsmeraldaSubtitle",
                ("Sistema de Punto de Venta y ERP",
                 "Point of Sale and ERP System") },

            // VAVILL
            { "ProjVavillSubtitle", ("ERP modular de manufactura — proyecto personal", "Modular manufacturing ERP — personal project") },
            { "ProjVavillDesc", ("Proyecto personal de software para organizar procesos de manufactura y administración en módulos: producción, mantenimiento, activos IT, recursos humanos y auditorías. La arquitectura separa los dominios de negocio para facilitar su mantenimiento y evolución.", "A personal software project that organizes manufacturing and administration processes into modules: production, maintenance, IT assets, human resources and audits. Its architecture separates business domains to make the system easier to maintain and extend.") },
            { "StatusInDevelopment", ("En desarrollo", "In development") },

            // CNCIMS
            { "ProjCncSubtitle",
                ("Estación CNC de grabado con software CAM propio",
                 "CNC engraving station with custom CAM software") },
            { "ProjCncDesc", ("Convertí una cortadora láser fuera de servicio en una estación de grabado mecánico de tres ejes y desarrollé su aplicación CAD/CAM.", "Converted an out-of-service laser cutter into a three-axis mechanical engraving station and developed its CAD/CAM application.") },

            // Secciones y botones de Proyectos (el detalle de cada tarjeta vive en Projects.razor)
            { "ProjOthersTitle", ("Otros proyectos",   "Other projects")     },
            { "ViewDocsShort", ("Ver proyecto", "View project") },
            { "ViewDemo",        ("Ver demo",          "View demo")          },

            // ══════════════════════════════════════════
            //  EXPERIENCE — Experiencia
            // ══════════════════════════════════════════
            { "ExpSubtitle", ("Experiencia en integración industrial, automatización y desarrollo.", "Experience in industrial integration, automation and development.") },

            { "Exp1Status",  ("Finalizado", "Completed") },
            { "Exp1Title", ("Desarrollador Jr. / Residente de Ingeniería", "Junior Developer / Engineering Intern") },
            { "Exp1Company", ("Julian Electric de México", "Julian Electric de México") },
            { "Exp1Intro", ("Enero–diciembre de 2025; residencia formal de junio a diciembre. Desarrollo de automatización, electrónica y software con apoyo directo a manufactura.", "January–December 2025; formal engineering residency from June to December. Automation, electronics and software development with direct manufacturing support.") },

            { "Exp1B1", ("Desarrollo y pruebas de un prototipo funcional de asistencia visual para medición de cable con LED y LiDAR.", "Development and testing of a functional cable measurement assistance prototype using LEDs and LiDAR.") },
            { "Exp1B2", ("Diseño de tarjetas de control con ESP32, optoacopladores y relevadores para integrar señales industriales con sistemas embebidos.", "Designed ESP32 control boards with optocouplers and relays to interface industrial signals with embedded systems.") },
            { "Exp1B3", ("Desarrollo de aplicaciones C#/.NET y bases SQL Server para trazabilidad de producción, órdenes de trabajo y gestión de información.", "Developed C#/.NET applications and SQL Server databases for production traceability, work orders and information management.") },
            { "Exp1B4", ("Desarrollo de herramientas de inventario y gestión de activos IT, asignaciones, mantenimiento y auditorías.", "Development of IT asset and inventory tools for assignments, maintenance and audits.") },
            { "Exp1B5", ("Participación en APQP, PPAP, análisis de OEE y propuestas de mejora de procesos.", "Participation in APQP, PPAP, OEE analysis and process improvement proposals.") },
            { "Exp1B6", ("Soporte directo en piso de producción y diagnóstico de incidencias eléctricas, electrónicas, neumáticas y de control.", "Direct production-floor support and troubleshooting of electrical, electronic, pneumatic and control issues.") },
            { "Exp1B7", ("Desarrollo de un poka-yoke que valida terminales a partir de la orden de producción e inhibe el prensado de componentes incorrectos.", "Developed an error-proofing system that validates terminals against the production order and inhibits crimping when components do not match.") },

            { "Exp1B8", ("Programación e integración de una celda de cambio de moldes con Siemens S7-1200, FANUC y PROFINET; validación funcional en pruebas.", "Programmed and integrated a mold-change cell using Siemens S7-1200, FANUC and PROFINET, with functional validation during trials.") },
            { "Exp1Location", ("Saltillo, Coahuila", "Saltillo, Coahuila, Mexico") },

            { "ExpWorkTitle", ("Experiencia laboral", "Work experience") },
            { "ExpSeeAbout",  ("Ver formación y certificaciones", "See education & certifications") },

            // Puesto actual. No se publica cliente final, proyecto ni planta: se describe en genérico.
            { "Exp0Status",   ("Actual", "Current") },
            { "Exp0Title", ("Electromecánico", "Electromechanical Technician") },
            { "Exp0Company", ("Magna · Cosma Innovative Manufacturing Solutions (CIMS)", "Magna · Cosma Innovative Manufacturing Solutions (CIMS)") },
            { "Exp0Period",   ("Jun 2026 – actual", "Jun 2026 – present") },
            { "Exp0Location", ("Ramos Arizpe, Coahuila · asignación internacional en EE. UU.", "Ramos Arizpe, Mexico · international assignment in the USA") },
            { "Exp0B1", ("Integración eléctrica y neumática de líneas de ensamble automotriz: instalación de sensores, motores y redes industriales, y verificaciones previas a energización.", "Electrical and pneumatic integration of automotive assembly lines: installation of sensors, motors and industrial networks, and pre-energization checks.") },
            { "Exp0B2", ("Planificación y seguimiento de materiales para integración industrial; coordinación de entregas y disponibilidad con ingeniería, almacén y logística.", "Materials planning and tracking for industrial integration; coordinating deliveries and availability with engineering, warehouse and logistics teams.") },
            { "Exp0B3", ("Revisión de diagramas EPLAN y layouts en campo, identificación de discrepancias y propuestas de solución a ingeniería.", "Field review of EPLAN diagrams and layouts, identification of discrepancies and proposed solutions for engineering review.") },
            { "Exp0B4", ("Conversión de una cortadora láser fuera de servicio en estación de grabado mecánico mediante control ESP32-S3, integración de tres ejes y desarrollo de software CAD/CAM en C# y WPF.", "Converted an out-of-service laser cutter into a mechanical engraving station through ESP32-S3 control, three-axis motion integration and custom CAD/CAM software in C# and WPF.") },
            { "Exp0B5", ("Desarrollo de herramientas propias para conciliar reportes, consultar existencias y dar seguimiento a materiales de instalación.", "Developed personal tools for reconciling reports, checking stock and tracking installation materials.") },
            { "Exp0B6", ("Verificación de entradas y salidas, señales PLC–robot y operación manual de robots FANUC y KUKA durante la integración.", "I/O checks, PLC–robot signal verification and manual operation of FANUC and KUKA robots during integration.") },

            // Formación (datos del CV; se muestra en Sobre mí)
            { "Edu1Degree",    ("Ingeniería en Mecatrónica", "Mechatronics Engineering") },
            { "Edu1Specialty",
                ("Especialidad en Automatización de Procesos de Manufactura",
                 "Specialization in Manufacturing Process Automation") },
            { "Edu1School",    ("Instituto Tecnológico de Saltillo", "Instituto Tecnológico de Saltillo") },
            { "Edu1Location",  ("Saltillo, Coahuila",  "Saltillo, Coahuila, Mexico") },
            { "Edu1B1", ("Egreso en diciembre de 2025; titulación en trámite. Coordinación de equipos en proyectos académicos.", "Graduated in December 2025; formal degree conferral pending. Coordinated teams in academic projects.") },

            { "Edu2School",    ("Instituto Central Coahuila", "Instituto Central Coahuila") },
            { "Edu2Location",  ("Monclova, Coahuila",  "Monclova, Coahuila, Mexico") },
            { "Edu2B1", ("Liderazgo del equipo de robótica Dynamo en competencias estatales y nacionales.", "Led the Dynamo robotics team in state and national competitions.") },

            // ══════════════════════════════════════════
            //  CONTACT — Contacto
            // ══════════════════════════════════════════
            { "ContactHero", ("Contacto profesional", "Get in touch") },
            { "ContactSubtitle", ("Me interesan los proyectos de controles, automatización, sistemas embebidos y software industrial.", "I am interested in controls, automation, embedded systems and industrial software projects.") },

            { "ContactEmailTitle", ("Correo Electrónico", "Email") },
            { "ContactEmailDesc", ("Consultas profesionales y solicitudes de CV.", "Professional inquiries and resume requests.") },
            { "ContactEmailBtn",   ("Enviar Correo",  "Send Email")   },

            { "ContactLinkedInDesc", ("Conectemos profesionalmente.", "Let's connect professionally.") },
            { "ContactLinkedInBtn",  ("Ver Perfil", "View Profile")  },

            { "ContactGitHubDesc", ("Consulta mis proyectos y contribuciones públicas.", "Explore my public projects and contributions.") },
            { "ProjCncName", ("Retrofit CNC industrial", "Industrial CNC retrofit") },
            { "CaseMaterialsName", ("Gestión de materiales", "Materials planning") },
            { "CaseMaterialsSubtitle", ("Digitalización de la integración industrial", "Digital tools for industrial integration") },
            { "CaseMaterialsDesc", ("Desarrollé herramientas para conciliar requerimientos, existencias y reportes de materiales, y detectar faltantes antes de la instalación.", "Developed tools to reconcile requirements, stock and materials reports, and identify shortages before installation.") },
            { "CaseRoboticName", ("Celda robotizada", "Robotic cell") },
            { "CaseRoboticSubtitle", ("Cambio de moldes por orden de producción", "Work-order-driven mold changes") },
            { "CaseRoboticDesc", ("Programación e integración de un PLC Siemens y un robot FANUC para automatizar el cambio de moldes en estaciones de prensado.", "Programmed and integrated a Siemens PLC and a FANUC robot to automate mold changes at press stations.") },
        };
    }
}
