using NGO.Models;

namespace NGO.Data
{
    public static class SitePageSeed
    {
        public static IEnumerable<SitePage> Create() => new List<SitePage>
        {
            new SitePage
            {
                Slug = "what-we-do",
                Title = "What we do",
                Summary = "How Give-AID connects donors, NGOs and communities.",
                SortOrder = 1,
                ShowInAboutMenu = true,
                Body = "Give-AID brings together non-governmental organisations that run welfare activities for children, families, students, people with disabilities, women, youth and older people.\n\nWe publish the programmes each NGO is running, collect donation pledges for the causes that need support, and keep donors informed about what their contribution is funding.\n\nEvery partner and NGO listed on this site is reviewed by the Give-AID administrator before it appears in the public directory."
            },
            new SitePage
            {
                Slug = "our-mission",
                Title = "Our mission",
                Summary = "Making community support transparent and easy to join.",
                SortOrder = 2,
                ShowInAboutMenu = true,
                Body = "Our mission is to make community support transparent, accessible and easy to take part in.\n\nWe want every donor to know which cause they are supporting, which organisation delivers the work, and how the programme is progressing.\n\nWe also want every NGO that joins the network to have a simple, dependable way to reach people who can help."
            },
            new SitePage
            {
                Slug = "our-team",
                Title = "Our team",
                Summary = "The people and volunteers behind Give-AID.",
                SortOrder = 3,
                ShowInAboutMenu = true,
                Body = "Give-AID is run by a small coordination team supported by volunteers from each partner organisation.\n\nOur team looks after the website, reviews NGO and partner listings, answers donor queries and helps organisations plan their welfare programmes.\n\nIf you would like to volunteer, raise a query through the Help Centre and tell us how you would like to help."
            },
            new SitePage
            {
                Slug = "career-with-us",
                Title = "Career with us",
                Summary = "Work and volunteer opportunities at Give-AID.",
                SortOrder = 4,
                ShowInAboutMenu = true,
                Body = "We work with programme coordinators, community volunteers and partner organisations across education, health care and disability support.\n\nOpen roles are shared with registered members first. Register an account, then use the Help Centre to tell us which area interests you.\n\nWe welcome applications from people with direct experience of the communities we serve."
            },
            new SitePage
            {
                Slug = "our-achievements",
                Title = "Our achievements",
                Summary = "What the network has delivered so far.",
                SortOrder = 5,
                ShowInAboutMenu = true,
                Body = "Since launch, the Give-AID network has supported school supply drives, community health days and learning programmes for children with special needs.\n\nOur partners have contributed funds, materials and volunteers, and our member organisations have helped us reach families in several neighbourhoods.\n\nThe Gallery section shows photographs from the programmes that have already taken place."
            },
            new SitePage
            {
                Slug = "our-supporters",
                Title = "Our supporters",
                Summary = "The companies and funds that make the work possible.",
                SortOrder = 6,
                ShowInAboutMenu = true,
                Body = "Give-AID was established with the help of contributions from major companies and community funds.\n\nOur supporting partners provide funding, supplies and volunteers for the welfare programmes listed on this site.\n\nYou can see every supporter, with their logo and contribution summary, on the Our Partners page."
            },
            new SitePage
            {
                Slug = "read-about-us",
                Title = "Read about us",
                Summary = "The story and purpose of the Give-AID network.",
                SortOrder = 7,
                ShowInAboutMenu = true,
                Body = "Give-AID began as a shared platform for NGOs that were each raising funds on their own.\n\nBy listing every organisation, programme and cause in one place, we make it easier for donors to find work they care about and easier for NGOs to be found.\n\nThis website is maintained by the Give-AID administrator, who edits these pages, reviews partner and NGO details, and replies to queries from members."
            },
            new SitePage
            {
                Slug = "help-centre",
                Title = "Help Centre",
                Summary = "Answers to common questions about giving and joining.",
                SortOrder = 10,
                ShowInAboutMenu = false,
                Body = "How do I donate?\nRegister an account, open the Donate page, choose a cause, enter the amount and complete the card form. The card form is a demo and no real payment is taken.\n\nCan I donate without registering?\nNo. Donation pledges are tied to a member account so you can see your history and receipts.\n\nHow do I join a programme?\nOpen Our programmes, choose an upcoming programme and select Register interest on its details page.\n\nHow do I invite a friend?\nSigned-in members can open Invite a friend and send an email invitation.\n\nStill need help?\nSend us a query and the administrator will reply."
            },
            new SitePage
            {
                Slug = "contact-us",
                Title = "Contact Us",
                Summary = "Reach the Give-AID team.",
                SortOrder = 11,
                ShowInAboutMenu = false,
                Body = "Use the form below to send a query to the Give-AID administrator. Include your membership email so we can match your request to your account.\n\nWe answer questions about donations, programmes, volunteer opportunities, partner listings and NGO registration.\n\nYour query and our reply are visible to you under My queries once you are signed in."
            },
            new SitePage
            {
                Slug = "donate",
                Title = "Donate",
                Summary = "Your donation supports a specific cause. Choose a cause, enter an amount and complete the demo card form. No real payment is taken.",
                SortOrder = 12,
                ShowInAboutMenu = false,
                Body = "Donations are recorded against the cause you choose. The card form is a demonstration: the details are validated, but only the card brand and the last four digits are stored."
            }
        };
    }
}
