### IdentityEventActorIdentificationState
The field that represents the state of the actor.

- ACTOR_STATE_UNSPECIFIED - Unspecified actor state.
- ACTOR_STATE_IDENTIFIED - Actor has been successfully identified.
- ACTOR_STATE_IDENTIFYING - Actor identification is in progress (recent event).
- ACTOR_STATE_UNIDENTIFIED - Actor could not be identified (old event).
- ACTOR_STATE_CANDIDATE - Actor is one of several who may have made the change: the audit log
recorded that they updated the object in the window but carries no
value that would confirm which update was this one. Never the actor of
record; a recovery decision scoped to an actor does not reach a change
the actor is only a candidate for.
