using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;

namespace Nuclear_Arsenal_Manager_program
{
    public static class Translations
    {
        private static readonly Dictionary<string, string[]> translations = new Dictionary<string, string[]>
        {
            // PROFILE
            { "PROFILE", new[] { "PROFIL", "PERFIL" } },
            { "ID: {0}", new[] { "ID : {0}", "ID: {0}" } },
            { "FULL NAME: {0}", new[] { "NOM COMPLET : {0}", "NOMBRE COMPLETO: {0}" } },
            { "CLEARANCE: {0}", new[] { "HABILITATION : {0}", "AUTORIZACIÓN: {0}" } },
            { "SITE: {0}", new[] { "SITE : {0}", "SITIO: {0}" } },

            // TOP OF THE DASHBOARD
            { "Strategic Arms Readiness Management System", new[] { "Système de gestion de l'état de préparation des armes stratégiques", "Sistema de gestión de la preparación de armas estratégicas" } },
            { "STRATEGIC ARMS READINESS MANAGEMENT SYSTEM", new[] { "SYSTÈME DE GESTION DE L'ÉTAT DES ARMES STRATÉGIQUES", "SISTEMA DE GESTIÓN DE ARMAS ESTRATÉGICAS" } },
            { "WELCOME, {0}", new[] { "BIENVENUE, {0}", "BIENVENIDO/A, {0}" } },
            { "STATUS: STABLE", new[] { "ÉTAT : STABLE", "ESTADO: ESTABLE" } },
            { "END SESSION", new[] { "DÉCONNEXION", "SALIR" } },
            { "REFRESH", new[] { "ACTUALISER", "ACTUALIZAR" } },

            // SITES TAB
            { "SITES", new[] { "SITES", "SITIOS" } },
            { "INVENTORY", new[] { "INVENTAIRE", "INVENTARIO" } },
            { "INVENTORY: {0}", new[] { "INVENTAIRE : {0}", "INVENTARIO: {0}" } },
            { "NO SITE SELECTED", new[] { "AUCUN SITE SÉLECTIONNÉ", "NINGÚN SITIO SELECCIONADO" } },
            { "NO SITE ASSIGNED", new[] { "AUCUN SITE ATTRIBUÉ", "NINGÚN SITIO ASIGNADO" } },
            { "{0} ASSET", new[] { "{0} ACTIF", "{0} ACTIVO" } },
            { "{0} ASSETS", new[] { "{0} ACTIFS", "{0} ACTIVOS" } },
            { "CAPACITY {0}", new[] { "CAPACITÉ {0}", "CAPACIDAD {0}" } },

            // COMMUNICATIONS TAB
            { "COMMUNICATIONS", new[] { "COMMUNICATIONS", "COMUNICACIONES" } },
            { "REQUESTS", new[] { "DEMANDES", "SOLICITUDES" } },
            { "NEW REQUEST", new[] { "NOUVELLE DEMANDE", "NUEVA SOLICITUD" } },
            { "SUBMIT", new[] { "ENVOYER", "ENVIAR" } },
            { "REVIEW SELECTED REQUEST", new[] { "EXAMINER LA DEMANDE SÉLECTIONNÉE", "REVISAR LA SOLICITUD SELECCIONADA" } },
            { "APPROVE", new[] { "APPROUVER", "APROBAR" } },
            { "REJECT", new[] { "REJETER", "RECHAZAR" } },
            { "REPORTS (ACTIVITY LOG)", new[] { "RAPPORTS (JOURNAL D'ACTIVITÉ)", "INFORMES (REGISTRO DE ACTIVIDAD)" } },

            // OPERATIONS TAB
            { "OPERATIONS", new[] { "OPÉRATIONS", "OPERACIONES" } },
            { "SITE INFORMATION", new[] { "INFORMATIONS SUR LE SITE", "INFORMACIÓN DEL SITIO" } },
            { "ACTION CENTER", new[] { "CENTRE D'ACTIONS", "CENTRO DE ACCIONES" } },
            { "PERSONNEL", new[] { "PERSONNEL", "PERSONAL" } },
            { "REGION: {0}", new[] { "RÉGION : {0}", "REGIÓN: {0}" } },
            { "SECURITY LEVEL: {0}", new[] { "NIVEAU DE SÉCURITÉ : {0}", "NIVEL DE SEGURIDAD: {0}" } },
            { "CAPACITY: {0} / {1} USED", new[] { "CAPACITÉ : {0} / {1} UTILISÉE", "CAPACIDAD: {0} / {1} UTILIZADA" } },
            { "INCOMING ASSETS: {0}", new[] { "ACTIFS EN ROUTE : {0}", "ACTIVOS EN CAMINO: {0}" } },
            { "DIRECTOR: {0}", new[] { "DIRECTION : {0}", "DIRECCIÓN: {0}" } },
            { "NONE", new[] { "AUCUNE", "NINGUNA" } },
            { "PERSONNEL: {0}", new[] { "PERSONNEL : {0}", "PERSONAL: {0}" } },
            { "TRANSFERS", new[] { "TRANSFERTS", "TRANSFERENCIAS" } },
            { "CONFIRM ARRIVAL", new[] { "CONFIRMER", "CONFIRMAR" } },
            { "CHANGE STATUS", new[] { "CHANGER LE STATUT", "CAMBIAR ESTADO" } },
            { "UPDATE", new[] { "MODIFIER", "MODIFICAR" } },
            { "REQUEST TRANSFER TO", new[] { "DEMANDER UN TRANSFERT VERS", "SOLICITAR TRANSFERENCIA A" } },
            { "REQUEST", new[] { "DEMANDER", "SOLICITAR" } },
            { "Assets with an open transfer are locked until it is rejected or completed.", new[] { "Les actifs ayant un transfert en cours sont verrouillés jusqu'à son rejet ou son achèvement.", "Los activos con una transferencia abierta quedan bloqueados hasta que se rechace o se complete." } },
            { "ADD STAFF TO THIS SITE", new[] { "AJOUTER DU PERSONNEL À CE SITE", "AÑADIR PERSONAL A ESTE SITIO" } },
            { "ASSIGN", new[] { "AFFECTER", "ASIGNAR" } },
            { "SELECTED EMPLOYEE", new[] { "EMPLOYÉ SÉLECTIONNÉ", "EMPLEADO SELECCIONADO" } },
            { "REMOVE FROM SITE", new[] { "RETIRER DU SITE", "QUITAR DEL SITIO" } },
            { "No site", new[] { "Aucun site", "Sin sitio" } },

            // TABLE HEADERS
            { "Site", new[] { "Site", "Sitio" } },
            { "Region", new[] { "Région", "Región" } },
            { "Capacity", new[] { "Capacité", "Capacidad" } },
            { "Security Level", new[] { "Niveau de sécurité", "Nivel de seguridad" } },
            { "Assets", new[] { "Actifs", "Activos" } },
            { "Asset", new[] { "Actif", "Activo" } },
            { "Serial Number", new[] { "Numéro de série", "Número de serie" } },
            { "Name", new[] { "Nom", "Nombre" } },
            { "Full Name", new[] { "Nom complet", "Nombre completo" } },
            { "Category", new[] { "Catégorie", "Categoría" } },
            { "Status", new[] { "Statut", "Estado" } },
            { "From", new[] { "De", "De" } },
            { "To", new[] { "Vers", "A" } },
            { "Position", new[] { "Position", "Posición" } },
            { "Request", new[] { "Demande", "Solicitud" } },
            { "Submitted", new[] { "Date d'envoi", "Fecha de envío" } },
            { "Time", new[] { "Date et heure", "Fecha y hora" } },
            { "Staff", new[] { "Employé", "Empleado" } },
            { "Action", new[] { "Action", "Acción" } },
            { "Open Transfer", new[] { "Transfert en cours", "Transferencia abierta" } },

            // VALUES THAT COME FROM THE DATABASE
            { "ALL STATUSES", new[] { "TOUS LES STATUTS", "TODOS LOS ESTADOS" } },
            { "Active", new[] { "En service", "En servicio" } },
            { "In Storage", new[] { "En stockage", "Almacenado" } },
            { "In Transit", new[] { "En transit", "En tránsito" } },
            { "Under Maintenance", new[] { "En maintenance", "En mantenimiento" } },
            { "Decommissioned", new[] { "Mis hors service", "Fuera de servicio" } },
            { "Pending", new[] { "En attente", "Pendiente" } },
            { "Approved", new[] { "Approuvé", "Aprobada" } },
            { "Rejected", new[] { "Rejeté", "Rechazada" } },
            { "Completed", new[] { "Terminé", "Completada" } },
            { "Yes", new[] { "Oui", "Sí" } },
            { "No", new[] { "Non", "No" } },
            { "ADMINISTRATOR", new[] { "ADMINISTRATEUR", "ADMINISTRADOR" } },
            { "SITE DIRECTOR", new[] { "DIRECTEUR DE SITE", "DIRECTOR DE SITIO" } },
            { "REGULAR", new[] { "RÉGULIER", "REGULAR" } },
            { "Cruise Missile", new[] { "Missile de croisière", "Misil de crucero" } },
            { "Gravity Bomb", new[] { "Bombe à gravité", "Bomba de gravedad" } },

            // MESSAGE BOX TITLES
            { "New Request", new[] { "Nouvelle demande", "Nueva solicitud" } },
            { "Review Request", new[] { "Examen de la demande", "Revisar solicitud" } },
            { "Operations", new[] { "Opérations", "Operaciones" } },
            { "Change Status", new[] { "Changer le statut", "Cambiar estado" } },
            { "Request Transfer", new[] { "Demande de transfert", "Solicitar transferencia" } },
            { "Review Transfer", new[] { "Examen du transfert", "Revisar transferencia" } },
            { "Confirm Arrival", new[] { "Confirmer l'arrivée", "Confirmar llegada" } },
            { "Assign Staff", new[] { "Affecter du personnel", "Asignar personal" } },
            { "Remove Staff", new[] { "Retirer du personnel", "Quitar personal" } },

            // MESSAGES
            { "Database Error: ", new[] { "Erreur de base de données : ", "Error de base de datos: " } },
            { "Please describe your request in at least 10 characters.", new[] { "Veuillez décrire votre demande en au moins 10 caractères.", "Describa su solicitud con al menos 10 caracteres." } },
            { "Requests can be at most 1000 characters.", new[] { "Les demandes ne peuvent pas dépasser 1000 caractères.", "Las solicitudes pueden tener como máximo 1000 caracteres." } },
            { "Your request was sent to the administrator.", new[] { "Votre demande a été envoyée à l'administrateur.", "Su solicitud se envió al administrador." } },
            { "Your request was sent to your site director.", new[] { "Votre demande a été envoyée à votre directeur de site.", "Su solicitud se envió a su director de sitio." } },
            { "Approve request #{0}?", new[] { "Approuver la demande n° {0} ?", "¿Aprobar la solicitud n.º {0}?" } },
            { "Reject request #{0}?", new[] { "Rejeter la demande n° {0} ?", "¿Rechazar la solicitud n.º {0}?" } },
            { "This request was already reviewed.", new[] { "Cette demande a déjà été examinée.", "Esta solicitud ya fue revisada." } },
            { "{0} already has this status.", new[] { "{0} a déjà ce statut.", "{0} ya tiene este estado." } },
            { "Change {0} from {1} to {2}?", new[] { "Changer le statut de {0} de « {1} » à « {2} » ?", "¿Cambiar el estado de {0} de «{1}» a «{2}»?" } },
            { "This asset was moved or has an open transfer.", new[] { "Cet actif a été déplacé ou a un transfert en cours.", "Este activo fue trasladado o tiene una transferencia abierta." } },
            { "Request the transfer of {0} to {1}?", new[] { "Demander le transfert de {0} vers {1} ?", "¿Solicitar la transferencia de {0} a {1}?" } },
            { "This asset was moved, decommissioned or already has an open transfer.", new[] { "Cet actif a été déplacé, mis hors service ou a déjà un transfert en cours.", "Este activo fue trasladado, está fuera de servicio o ya tiene una transferencia abierta." } },
            { "Approve transfer #{0}?", new[] { "Approuver le transfert n° {0} ?", "¿Aprobar la transferencia n.º {0}?" } },
            { "This transfer was already reviewed, or the destination site is full.", new[] { "Ce transfert a déjà été examiné, ou le site de destination est plein.", "Esta transferencia ya fue revisada o el sitio de destino está lleno." } },
            { "Reject transfer #{0}?", new[] { "Rejeter le transfert n° {0} ?", "¿Rechazar la transferencia n.º {0}?" } },
            { "This transfer was already reviewed.", new[] { "Ce transfert a déjà été examiné.", "Esta transferencia ya fue revisada." } },
            { "Confirm that {0} arrived at {1}?", new[] { "Confirmer que {0} est arrivé à {1} ?", "¿Confirmar que {0} llegó a {1}?" } },
            { "This transfer was already completed.", new[] { "Ce transfert est déjà terminé.", "Esta transferencia ya fue completada." } },
            { "Assign {0} to {1}?", new[] { "Affecter {0} à {1} ?", "¿Asignar a {0} a {1}?" } },
            { "This employee was already assigned to a site.", new[] { "Cet employé est déjà affecté à un site.", "Este empleado ya fue asignado a un sitio." } },
            { "Remove {0} from {1}? Their account is kept.", new[] { "Retirer {0} de {1} ? Son compte sera conservé.", "¿Quitar a {0} de {1}? Su cuenta se conservará." } },
            { "This employee is no longer at this site.", new[] { "Cet employé n'est plus sur ce site.", "Este empleado ya no está en este sitio." } }
        };

        public static string Get(string english, params object[] values)
        {
            string language = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
            string text = english;

            if (translations.ContainsKey(english))
            {
                if (language == "fr") text = translations[english][0];
                if (language == "es") text = translations[english][1];
            }

            return values.Length == 0 ? text : string.Format(text, values);
        }

        public static void Apply(Control control)
        {
            if (control is TextBox || control is ComboBox || control is DataGridView)
            {
                return;
            }

            if (control.Tag == null)
            {
                control.Tag = control.Text;
            }

            control.Text = Get(control.Tag.ToString());

            foreach (Control child in control.Controls)
            {
                Apply(child);
            }
        }
    }
}