import type { ParsedRequirementAst } from '../../../../../domain/requirements/requirement.schema';

/**
 * Authored behavior requirement for the csharp-aspnet demo cache. Merged at
 * precompute time alongside LLM-extracted technical scenarios so the homepage
 * hero can show human-readable BDD. Predicates are still LLM-derived at
 * precompute; only the step text is authored.
 */
export const CSHARP_ASPNET_HERO_BEHAVIOR_SURFACE = '/controllers/tickets' as const;

export const CSHARP_ASPNET_HERO_BEHAVIOR_REQUIREMENT: ParsedRequirementAst = {
  id: 'csharp/csharp-aspnet-hero-behavior-checkout',
  featureTitle: 'Ticket validation at checkout',
  area: CSHARP_ASPNET_HERO_BEHAVIOR_SURFACE,
  linkedFiles: [
    'Controllers/CheckoutController.cs',
    'Controllers/TicketsController.cs',
    'Services/CheckoutService.cs',
    'Services/TicketService.cs',
  ],
  scenarios: [
    {
      id: 'csharp/csharp-aspnet-hero-behavior-checkout-1',
      title: 'Invalid ticket codes are rejected at checkout',
      audience: 'behavior',
      given: [
        {
          id: 'csharp/csharp-aspnet-hero-behavior-checkout-1-g1',
          text: 'I am entering a ticket code at checkout',
        },
      ],
      when: [
        {
          id: 'csharp/csharp-aspnet-hero-behavior-checkout-1-w1',
          text: 'I submit a code other than VIP-2026',
        },
      ],
      then: [
        {
          id: 'csharp/csharp-aspnet-hero-behavior-checkout-1-t1',
          text: 'I see a clear error message',
        },
        {
          id: 'csharp/csharp-aspnet-hero-behavior-checkout-1-t2',
          text: 'the ticket is not accepted',
        },
      ],
    },
  ],
};
