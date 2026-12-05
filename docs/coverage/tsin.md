# tsin: Trade Services Initiation

13 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `tsin.001.001.01` **latest** | Invoice Financing Request | 384 | 0 | 3 | 0 |
| ✅ | `tsin.002.001.01` **latest** | Invoice Financing Request Status | 319 | 0 | 3 | 0 |
| ✅ | `tsin.003.001.01` **latest** | Invoice Financing Cancellation Request | 159 | 0 | 0 | 0 |
| ✅ | `tsin.004.001.01` **latest** | Financial Invoice | 1,385 | 1 | 0 | 0 |
| ✅ | `tsin.005.001.01` **latest** | Undertaking Application | 933 | 19 | 0 | 0 |
| ✅ | `tsin.006.001.01` **latest** | Invoice Assignment Request | 3,749 | 0 | 64 | 0 |
| ✅ | `tsin.007.001.01` **latest** | Invoice Assignment Status | 3,749 | 0 | 64 | 0 |
| ✅ | `tsin.008.001.01` **latest** | Invoice Assignment Notification | 3,749 | 0 | 64 | 0 |
| ✅ | `tsin.009.001.01` **latest** | Party Registration And Guarantee Request | 3,621 | 0 | 69 | 0 |
| ✅ | `tsin.010.001.01` **latest** | Party Registration And Guarantee Status | 3,621 | 0 | 69 | 0 |
| ✅ | `tsin.011.001.01` **latest** | Party Registration And Guarantee Notification | 3,621 | 0 | 69 | 0 |
| ✅ | `tsin.012.001.01` **latest** | Party Registration And Guarantee Acknowledgement | 3,622 | 0 | 69 | 0 |
| ✅ | `tsin.013.001.01` **latest** | Invoice Assignment Acknowledgement | 3,749 | 0 | 64 | 0 |

[All areas](../MessageCoverage.md)
