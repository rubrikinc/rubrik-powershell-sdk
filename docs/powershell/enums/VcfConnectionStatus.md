### VcfConnectionStatus
Rubrik's connection status for a VCF fleet or instance.

- UNKNOWN - Rubrik has not completed a refresh of the object.
- CONNECTED - Rubrik completed a refresh of the object.
- DISCONNECTED - Rubrik cannot reach or authenticate to the object. Reported for a VCF
instance whose SDDC Manager is unreachable or rejected its credential; an
update of the instance's credential completes a rejected one. Not reported
for a VCF fleet.
