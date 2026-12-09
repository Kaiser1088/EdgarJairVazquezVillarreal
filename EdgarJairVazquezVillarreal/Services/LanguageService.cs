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
            { "DownloadCV",     ("Descargar CV","Download CV") },
            { "DownloadCVFull", ("Descargar CV Completo","Download Full CV") },
            { "NotFoundTitle",  ("Página no encontrada", "Page not found") },
            { "NotFoundText",
                ("La dirección que buscas no existe o cambió de lugar.",
                 "The page you are looking for doesn't exist or has moved.") },
            { "BackHome",       ("Volver al inicio", "Back to home") },
            { "ViewDocs",       ("Ver Documentación Completa","View Full Documentation") },

            // ══════════════════════════════════════════
            //  HOME — Inicio
            // ══════════════════════════════════════════
            // Hero
            { "HeroGreeting", ("Hola, soy", "Hi, I'm") },
            { "HeroRole1", ("Ingeniería mecatrónica", "Mechatronics engineering") },
            { "HeroRole2", ("Controles e integración industrial", "Controls & industrial integration") },
            { "HeroRole3", ("Software industrial y sistemas embebidos", "Industrial software & embedded systems") },
            { "HeroRole4", ("Ingeniería de proyectos", "Project engineering") },
            { "HeroTagline", ("Diseño e integro soluciones que conectan automatización, electrónica y software industrial. Me interesa transformar problemas técnicos en soluciones útiles para la operación.", "I design and integrate solutions that connect automation, electronics and industrial software. My focus is turning technical challenges into practical engineering solutions.") },
            { "ViewProjects",   ("Ver proyectos", "View projects") },

            // Cifras
            { "StatErp",       ("Sistemas ERP desarrollados",      "ERP systems built")         },
            { "StatEndpoints", ("Endpoints REST en VAVILL",        "REST endpoints in VAVILL")  },
            { "StatTests",     ("Pruebas automatizadas en CNCIMS", "Automated tests in CNCIMS") },
            { "StatCswp",      ("Certificación SOLIDWORKS",        "SOLIDWORKS certification")  },

            // Sobre mí: perfil
            { "AboutSubtitle", (
                "Quién soy, qué estudié y con qué herramientas trabajo.",
                "Who I am, what I studied and the tools I work with.") },
            { "BioP1", ("Soy egresado de Ingeniería en Mecatrónica, con especialidad en Automatización de Procesos de Manufactura y titulación en trámite. Mi experiencia abarca integración automotriz internacional, sistemas de control y planificación de materiales de proyectos industriales.", "I am a Mechatronics Engineering graduate specializing in Manufacturing Process Automation, with formal degree conferral pending. My experience spans international automotive integration, control systems and materials planning for industrial projects.") },
            { "BioP2", ("Me interesa comprender el sistema completo, identificar patrones y automatizar tareas repetitivas. He desarrollado soluciones que combinan electrónica, programación, redes industriales y datos para facilitar la operación. También desarrollo proyectos personales de software.", "I am interested in understanding complete systems, identifying patterns and automating repetitive tasks. I have developed solutions combining electronics, programming, industrial networks and data to support operations. I also build personal software projects.") },
            { "BioGoalLabel", ("Hacia dónde voy", "Where I'm headed") },
            { "BioGoal", ("Crecer en diseño de controles e ingeniería de proyectos, con el objetivo de coordinar equipos multidisciplinarios y dirigir proyectos de ingeniería.", "Grow in controls design and project engineering, with the goal of coordinating multidisciplinary teams and leading engineering projects.") },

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
            { "ProjEsmeraldaDesc",
                ("Sistema empresarial completo desarrollado desde cero para una tortillería. Cubre ventas, inventario, recursos humanos, proveedores y finanzas, con arquitectura distribuida entre dos ciudades.",
                 "Full-featured business system built from scratch for a tortilla manufacturer. Covers sales, inventory, HR, suppliers and finance, with a distributed architecture across two cities.") },

            // VAVILL
            { "ProjVavillSubtitle", ("ERP modular de manufactura — proyecto personal", "Modular manufacturing ERP — personal project") },
            { "ProjVavillDesc", ("Proyecto personal de ERP en .NET con arquitectura modular para recursos humanos, activos IT, producción, mantenimiento y auditorías. Es un desarrollo independiente; VAVILL es también el nombre de mi visión empresarial futura.", "Personal ERP project in .NET with a modular architecture for HR, IT assets, production, maintenance and audits. It is an independent development; VAVILL is also the name of my future business vision.") },
            { "StatusInDevelopment",
                ("En desarrollo activo", 
                 "In active development") },

            // CNCIMS
            { "ProjCncSubtitle",
                ("Estación CNC de grabado con software CAM propio",
                 "CNC engraving station with custom CAM software") },
            { "ProjCncDesc", ("Recuperación de una máquina de grabado fuera de servicio mediante control embebido, conversión a tres ejes y desarrollo de software CAD/CAM propio.", "Restoration of an out-of-service engraving machine through embedded control, three-axis conversion and custom CAD/CAM development.") },

            // Secciones y botones de Proyectos (el detalle de cada tarjeta vive en Projects.razor)
            { "ProjMoreTitle",   ("Más proyectos",     "More projects")      },
            { "ProjOthersTitle", ("Otros proyectos",   "Other projects")     },
            { "ViewDocsShort",   ("Ver documentación", "View documentation") },
            { "ViewDemo",        ("Ver demo",          "View demo")          },

            // ══════════════════════════════════════════
            //  EXPERIENCE — Experiencia
            // ══════════════════════════════════════════
            { "ExpSubtitle",
                ("Un recorrido por mi evolución técnica en la industria y el desarrollo de software.",
                 "A journey through my technical evolution in industry and software development.") },

            { "Exp1Status",  ("Finalizado", "Completed") },
            { "Exp1Title", ("Desarrollador Jr. / Residente de Ingeniería", "Junior Developer / Engineering Intern") },
            { "Exp1Company", ("Julian Electric de México", "Julian Electric de México") },
            { "Exp1Intro", ("Enero–diciembre de 2025; residencia formal de junio a diciembre. Desarrollo de automatización, electrónica y software con apoyo directo a manufactura.", "January–December 2025; formal engineering residency from June to December. Automation, electronics and software development with direct manufacturing support.") },

            { "Exp1B1", ("Desarrollo y pruebas de un prototipo de asistencia visual para medición de cable mediante LED y LiDAR; no liberado a producción permanente.", "Development and testing of a cable measurement assistance prototype using LEDs and LiDAR; not released to sustained production.") },
            { "Exp1B2", ("Diseño y prototipado de tarjetas electrónicas modulares basadas en ESP32, optoacopladores y relevadores para aplicaciones de control.", "Design and prototyping of modular ESP32-based electronic boards with optocouplers and relays for control applications.") },
            { "Exp1B3", ("Desarrollo de aplicaciones C#/.NET con SQL Server para trazabilidad y gestión de información industrial.", "Development of C#/.NET applications with SQL Server for traceability and industrial information management.") },
            { "Exp1B4", ("Desarrollo de herramientas de inventario y gestión de activos IT, asignaciones, mantenimiento y auditorías.", "Development of IT asset and inventory tools for assignments, maintenance and audits.") },
            { "Exp1B5", ("Participación en APQP, PPAP, análisis de OEE y propuestas de mejora de procesos.", "Participation in APQP, PPAP, OEE analysis and process improvement proposals.") },
            { "Exp1B6", ("Soporte directo en piso de producción y diagnóstico de incidencias eléctricas, electrónicas, neumáticas y de control.", "Direct production-floor support and troubleshooting of electrical, electronic, pneumatic and control issues.") },
            { "Exp1B7", ("Desarrollo de sistemas poka-yoke de validación de terminales e integración electroneumática de estaciones.", "Development of terminal validation error-proofing systems and electro-pneumatic station integration.") },

            { "Exp1B8", ("Programación e integración de una celda robotizada con Siemens S7-1200, FANUC y PROFINET, validada en pruebas.", "Programming and integration of a robotic cell with Siemens S7-1200, FANUC and PROFINET, validated during trials.") },
            { "Exp1Location", ("Saltillo, Coahuila", "Saltillo, Coahuila, Mexico") },

            { "ExpWorkTitle", ("Experiencia laboral", "Work experience") },
            { "ExpSeeAbout",  ("Ver formación y certificaciones", "See education & certifications") },

            // Puesto actual. No se publica cliente final, proyecto ni planta: se describe en genérico.
            { "Exp0Status",   ("Actual", "Current") },
            { "Exp0Title", ("Electromecánico de ensamble", "Electromechanical Assembly Technician") },
            { "Exp0Company", ("Magna · Cosma Innovative Manufacturing Solutions (CIMS)", "Magna · Cosma Innovative Manufacturing Solutions (CIMS)") },
            { "Exp0Period",   ("Jun 2026 – actual", "Jun 2026 – present") },
            { "Exp0Location", ("Ramos Arizpe, Coahuila · asignación internacional en EE. UU.", "Ramos Arizpe, Mexico · international assignment in the USA") },
            { "Exp0B1", ("Integración eléctrica y neumática de líneas de ensamble automotriz; instalación de tableros, sensores, motores y redes industriales, verificaciones previas a energización y pruebas funcionales con especialistas.", "Electrical and pneumatic integration of automotive assembly lines; installation of panels, sensors, motors and industrial networks, pre-energization checks and functional testing with specialists.") },
            { "Exp0B2", ("Seguimiento y distribución de materiales de un proyecto internacional: conciliación de BOM, reportes SAP, inventario físico y prioridades de instalación; coordinación con compras, almacén, logística y proyectos.", "Material tracking and allocation for an international project: reconciliation of BOMs, SAP reports, physical inventory and installation priorities; coordination with procurement, warehouse, logistics and project teams.") },
            { "Exp0B3", ("Interpretación de layouts y diagramas EPLAN, detección de discrepancias y propuestas de cambios de ingeniería para revisión y aprobación.", "Interpretation of layouts and EPLAN diagrams, identification of discrepancies and proposed engineering changes for review and approval.") },
            { "Exp0B4", ("Recuperación de una máquina de grabado CNC mediante control ESP32-S3, integración de movimiento y desarrollo de una aplicación CAD/CAM en C# y WPF.", "Restoration of a CNC engraving machine using ESP32-S3 control, motion integration and a custom C# and WPF CAD/CAM application.") },
            { "Exp0B5", ("Desarrollo de herramientas propias de inventario, seguimiento de materiales y dashboards para reducir el trabajo manual de preparación de reportes.", "Development of personal inventory, material tracking and dashboard tools to reduce manual reporting work.") },
            { "Exp0B6", ("Operación manual de robots FANUC y KUKA, I/O checkout y verificación de señales PLC–robot con especialistas.", "Manual operation of FANUC and KUKA robots, I/O checkout and PLC–robot signal verification with specialists.") },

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
            { "Edu2B1",
                ("Líder del equipo de robótica “Dynamo”: coordinación de 10 personas para competencias estatales y nacionales.",
                 "Leader of the “Dynamo” robotics team: coordinated 10 people for state and national competitions.") },

            // ══════════════════════════════════════════
            //  CONTACT — Contacto
            // ══════════════════════════════════════════
            { "ContactHero", ("Hablemos de ingeniería", "Let's talk engineering") },
            { "ContactSubtitle", ("Abierto a oportunidades en controles, automatización, software industrial e ingeniería de proyectos.", "Open to opportunities in controls, automation, industrial software and project engineering.") },

            { "ContactEmailTitle", ("Correo Electrónico", "Email") },
            { "ContactEmailDesc",  ("Para consultas detalladas o propuestas.", "For detailed inquiries or proposals.") },
            { "ContactEmailBtn",   ("Enviar Correo",  "Send Email")   },

            { "ContactLinkedInDesc", ("Conectemos profesionalmente.", "Let's connect professionally.") },
            { "ContactLinkedInBtn",  ("Ver Perfil", "View Profile")  },

            { "ContactGitHubDesc", ("Consulta mis proyectos y contribuciones públicas.", "Explore my public projects and contributions.") },
            { "ProjCncName", ("Retrofit CNC industrial", "Industrial CNC retrofit") },
            { "CaseMaterialsName", ("Gestión de materiales", "Materials planning") },
            { "CaseMaterialsSubtitle", ("Digitalización de la integración industrial", "Digital tools for industrial integration") },
            { "CaseMaterialsDesc", ("Herramientas de seguimiento de materiales, inventario y avance de instalación para apoyar un proyecto automotriz internacional.", "Material tracking, inventory and installation progress tools supporting an international automotive integration project.") },
            { "CaseRoboticName", ("Celda robotizada", "Robotic cell") },
            { "CaseRoboticSubtitle", ("Automatización de estaciones de prensado", "Press station automation") },
            { "CaseRoboticDesc", ("Integración Siemens y FANUC para una celda con cambios de moldes y trazabilidad por número de parte, validada en pruebas.", "Siemens and FANUC integration for a cell with mold changes and part-number traceability, validated in trials.") },
        };
    }
}
