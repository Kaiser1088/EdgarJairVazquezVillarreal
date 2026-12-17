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
            { "HeroRole1", ("Líneas de ensamble", "Assembly lines") },
            { "HeroRole2", ("Grabado CNC de tres ejes", "Three-axis CNC engraving") },
            { "HeroRole3", ("Medición de cable con LiDAR", "Cable measurement with LiDAR") },
            { "HeroRole4", ("Tarjetas de control", "Control boards") },
            { "HeroTagline", ("Me gusta entender cómo funcionan las cosas, cuestionar cómo podrían mejorar y llevar mis propias ideas a la práctica. Como ingeniero mecatrónico, disfruto explorar diferentes áreas de la ingeniería a través del diseño, la experimentación y el desarrollo tecnológico. Me interesa participar en proyectos desde su concepción hasta su implementación, afrontar nuevos retos y ampliar mis conocimientos mediante la experiencia. Me motiva la posibilidad de crear, innovar y desarrollar soluciones que generen un impacto real.", "I like understanding how things work, questioning how they could be improved and putting my own ideas into practice. As a mechatronics engineer, I enjoy exploring different areas of engineering through design, experimentation and technological development. I am interested in working on projects from concept to implementation, taking on new challenges and expanding my knowledge through experience. I am motivated by the opportunity to create, innovate and develop solutions that make a real impact.") },
            { "ViewProjects",   ("Ver proyectos", "View projects") },

            // Sobre mí: perfil
            { "AboutSubtitle", ("Mi formación, experiencia e intereses profesionales.", "My education, experience and professional interests.") },
            { "BioP1", ("Soy ingeniero mecatrónico, egresado del Instituto Tecnológico de Saltillo, con especialidad en Automatización de Procesos de Manufactura. Mi experiencia profesional abarca la integración industrial, los sistemas de control, el diseño electrónico, el desarrollo de software y la gestión de materiales en proyectos de ingeniería.", "I am a mechatronics engineer who graduated from the Instituto Tecnológico de Saltillo, specializing in Manufacturing Process Automation. My professional experience spans industrial integration, control systems, electronic design, software development, and materials management in engineering projects.") },
            { "BioP2", ("A lo largo de mi formación y experiencia profesional, he tenido la oportunidad de trabajar en proyectos de distinta naturaleza, desde el desarrollo de prototipos y aplicaciones hasta la integración de sistemas industriales. Esto me ha permitido ampliar mi perspectiva de la ingeniería y comprender la importancia de relacionar los conocimientos técnicos con las necesidades reales de cada proyecto.", "Throughout my education and professional experience, I have had the opportunity to work on a range of projects, from developing prototypes and applications to integrating industrial systems. This has allowed me to broaden my perspective on engineering and understand the importance of applying technical knowledge to the actual needs of each project.") },
            { "BioGoalLabel", ("Intereses profesionales", "Professional interests") },
            { "BioGoal", ("Me interesa continuar mi crecimiento profesional y personal, asumir responsabilidades de mayor alcance y participar en el desarrollo, gestión y coordinación de proyectos multidisciplinarios de ingeniería.", "I am interested in continuing to grow professionally and personally, taking on greater responsibilities, and contributing to the development, management, and coordination of multidisciplinary engineering projects.") },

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

            { "Exp1B1", ("Desarrollo y pruebas de un prototipo funcional de asistencia visual para medición de cable con LED y LiDAR.", "Developed and tested a working prototype that uses LEDs and LiDAR to guide cable measurement.") },
            { "Exp1B2", ("Diseño de tarjetas de control con ESP32, optoacopladores y relevadores para integrar señales industriales con sistemas embebidos.", "Designed ESP32 control boards with optocouplers and relays to interface industrial signals with embedded systems.") },
            { "Exp1B3", ("Desarrollo de aplicaciones C#/.NET y bases SQL Server para trazabilidad de producción, órdenes de trabajo y gestión de información.", "Developed C#/.NET applications and SQL Server databases for production traceability, work orders and information management.") },
            { "Exp1B4", ("Desarrollo de herramientas de inventario y gestión de activos IT, asignaciones, mantenimiento y auditorías.", "Developed tools to manage IT inventory, asset assignments, maintenance and audits.") },
            { "Exp1B5", ("Participación en APQP, PPAP, análisis de OEE y propuestas de mejora de procesos.", "Contributed to APQP, PPAP, OEE analysis and process improvement proposals.") },
            { "Exp1B6", ("Soporte directo en piso de producción y diagnóstico de incidencias eléctricas, electrónicas, neumáticas y de control.", "Provided shop-floor support and diagnosed electrical, electronic, pneumatic and control issues.") },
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
            { "Exp0B1", ("Integración eléctrica y neumática de líneas de ensamble automotriz: instalación de sensores, motores y redes industriales, y verificaciones previas a energización.", "Integrated electrical and pneumatic systems on automotive assembly lines, installed sensors, motors and industrial networks, and performed checks before power-up.") },
            { "Exp0B2", ("Planificación y seguimiento de materiales para integración industrial; coordinación de entregas y disponibilidad con ingeniería, almacén y logística.", "Planned and tracked materials for industrial integration and coordinated deliveries and stock availability with engineering, warehouse and logistics teams.") },
            { "Exp0B3", ("Revisión de diagramas EPLAN y layouts en campo, identificación de discrepancias y propuestas de solución a ingeniería.", "Reviewed EPLAN diagrams and layouts on site, identified discrepancies and proposed solutions to the engineering team.") },
            { "Exp0B4", ("Conversión de una cortadora láser fuera de servicio en estación de grabado mecánico mediante control ESP32-S3, integración de tres ejes y desarrollo de software CAD/CAM en C# y WPF.", "Converted an out-of-service laser cutter into a mechanical engraving station through ESP32-S3 control, three-axis motion integration and custom CAD/CAM software in C# and WPF.") },
            { "Exp0B5", ("Desarrollo de herramientas propias para conciliar reportes, consultar existencias y dar seguimiento a materiales de instalación.", "Developed personal tools for reconciling reports, checking stock and tracking installation materials.") },
            { "Exp0B6", ("Verificación de entradas y salidas, señales PLC–robot y operación manual de robots FANUC y KUKA durante la integración.", "Checked inputs and outputs, verified PLC–robot signals and manually operated FANUC and KUKA robots during integration.") },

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
