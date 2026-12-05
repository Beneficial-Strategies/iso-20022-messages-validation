# cain: Acquirer to Issuer Card Messages

76 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `cain.001.001.01` | Acquirer Authorisation Initiation | 757 | 0 | 0 | 0 |
| ✅ | `cain.001.001.02` | Authorisation Initiation | 2,147 | 0 | 1 | 0 |
| ✅ | `cain.001.001.04` | Authorisation Initiation | 2,463 | 0 | 1 | 0 |
| ✅ | `cain.001.001.05` **latest** | Authorisation Initiation | 2,494 | 0 | 0 | 0 |
| ✅ | `cain.002.001.01` | Acquirer Authorisation Response | 318 | 0 | 0 | 0 |
| ✅ | `cain.002.001.02` | Authorisation Response | 499 | 0 | 1 | 0 |
| ✅ | `cain.002.001.04` | Authorisation Response | 749 | 0 | 1 | 0 |
| ✅ | `cain.002.001.05` **latest** | Authorisation Response | 1,188 | 0 | 0 | 0 |
| ✅ | `cain.003.001.01` | Acquirer Financial Initiation | 778 | 0 | 0 | 0 |
| ✅ | `cain.003.001.02` | Financial Initiation | 2,147 | 0 | 1 | 0 |
| ✅ | `cain.003.001.04` | Financial Initiation | 3,343 | 0 | 1 | 0 |
| ✅ | `cain.003.001.05` **latest** | Financial Initiation | 3,506 | 0 | 0 | 0 |
| ✅ | `cain.004.001.01` | Acquirer Financial Response | 337 | 0 | 0 | 0 |
| ✅ | `cain.004.001.02` | Financial Response | 500 | 0 | 1 | 0 |
| ✅ | `cain.004.001.04` | Financial Response | 768 | 0 | 1 | 0 |
| ✅ | `cain.004.001.05` **latest** | Financial Response | 1,206 | 0 | 0 | 0 |
| ✅ | `cain.005.001.01` | Acquirer Reversal Initiation | 284 | 0 | 0 | 0 |
| ✅ | `cain.005.001.02` | Reversal Initiation | 585 | 0 | 1 | 0 |
| ✅ | `cain.005.001.04` | Reversal Initiation | 897 | 0 | 1 | 0 |
| ✅ | `cain.005.001.05` **latest** | Reversal Initiation | 1,238 | 0 | 0 | 0 |
| ✅ | `cain.006.001.01` | Acquirer Reversal Response | 240 | 0 | 0 | 0 |
| ✅ | `cain.006.001.02` | Reversal Response | 406 | 0 | 1 | 0 |
| ✅ | `cain.006.001.04` | Reversal Response | 524 | 0 | 1 | 0 |
| ✅ | `cain.006.001.05` **latest** | Reversal Response | 1,047 | 0 | 0 | 0 |
| ✅ | `cain.007.001.01` **latest** | Reconciliation Initiation | 180 | 0 | 0 | 0 |
| ✅ | `cain.008.001.01` **latest** | Reconciliation Response | 180 | 0 | 0 | 0 |
| ✅ | `cain.009.001.01` **latest** | Network Management Initiation | 127 | 0 | 0 | 0 |
| ✅ | `cain.010.001.01` **latest** | Network Management Response | 128 | 0 | 0 | 0 |
| ✅ | `cain.011.001.01` **latest** | Key Exchange Initiation | 323 | 0 | 0 | 0 |
| ✅ | `cain.012.001.01` **latest** | Key Exchange Response | 324 | 0 | 0 | 0 |
| ✅ | `cain.013.001.01` **latest** | Acquirer Rejection | 43 | 0 | 0 | 0 |
| ✅ | `cain.014.001.01` | Retrieval Fulfilment Initiation | 1,167 | 0 | 1 | 0 |
| ✅ | `cain.014.001.03` | Retrieval Fulfilment Initiation | 1,563 | 0 | 1 | 0 |
| ✅ | `cain.014.001.04` **latest** | Retrieval Fulfilment Initiation | 1,841 | 0 | 0 | 0 |
| ✅ | `cain.015.001.01` | Retrieval Fulfilment Response | 452 | 0 | 1 | 0 |
| ✅ | `cain.015.001.03` | Retrieval Fulfilment Response | 712 | 0 | 1 | 0 |
| ✅ | `cain.015.001.04` **latest** | Retrieval Fulfilment Response | 853 | 0 | 0 | 0 |
| ✅ | `cain.016.001.01` | Inquiry Initiation | 781 | 0 | 1 | 0 |
| ✅ | `cain.016.001.03` | Inquiry Initiation | 863 | 0 | 1 | 0 |
| ✅ | `cain.016.001.04` **latest** | Inquiry Verification Initiation | 1,203 | 0 | 0 | 0 |
| ✅ | `cain.017.001.01` | Inquiry Response | 451 | 0 | 1 | 0 |
| ✅ | `cain.017.001.03` | Inquiry Response | 683 | 0 | 1 | 0 |
| ✅ | `cain.017.001.04` **latest** | Inquiry Verification Response | 1,085 | 0 | 0 | 0 |
| ✅ | `cain.018.001.01` | Verification Initiation | 863 | 0 | 1 | 0 |
| ✅ | `cain.018.001.02` | Verification Initiation | 1,304 | 0 | 1 | 0 |
| ✅ | `cain.018.001.03` **latest** | Verification Initiation | 1,086 | 0 | 1 | 0 |
| ✅ | `cain.019.001.01` | Verification Response | 396 | 0 | 1 | 0 |
| ✅ | `cain.019.001.02` | Verification Response | 674 | 0 | 1 | 0 |
| ✅ | `cain.019.001.03` **latest** | Verification Response | 683 | 0 | 1 | 0 |
| ✅ | `cain.020.001.01` | Amendment | 219 | 0 | 1 | 0 |
| ✅ | `cain.020.001.03` | Amendment | 262 | 0 | 1 | 0 |
| ✅ | `cain.020.001.04` **latest** | Amendment | 243 | 0 | 0 | 0 |
| ✅ | `cain.021.001.01` | Retrieval Initiation | 1,174 | 0 | 1 | 0 |
| ✅ | `cain.021.001.03` | Retrieval Initiation | 1,577 | 0 | 1 | 0 |
| ✅ | `cain.021.001.04` **latest** | Retrieval Initiation | 1,875 | 0 | 0 | 0 |
| ✅ | `cain.022.001.01` | Retrieval Response | 451 | 0 | 1 | 0 |
| ✅ | `cain.022.001.03` | Retrieval Response | 711 | 0 | 1 | 0 |
| ✅ | `cain.022.001.04` **latest** | Retrieval Response | 852 | 0 | 0 | 0 |
| ✅ | `cain.023.001.01` | Card Management Initiation | 819 | 0 | 1 | 0 |
| ✅ | `cain.023.001.03` | Card Management Initiation | 866 | 0 | 1 | 0 |
| ✅ | `cain.023.001.04` **latest** | Card Management Initiation | 984 | 0 | 0 | 0 |
| ✅ | `cain.024.001.01` | Card Management Response | 465 | 0 | 1 | 0 |
| ✅ | `cain.024.001.03` | Card Management Response | 667 | 0 | 1 | 0 |
| ✅ | `cain.024.001.04` **latest** | Card Management Response | 859 | 0 | 0 | 0 |
| ✅ | `cain.025.001.01` | Addendum Initiation | 1,418 | 0 | 1 | 0 |
| ✅ | `cain.025.001.03` | Addendum Initiation | 1,762 | 0 | 1 | 0 |
| ✅ | `cain.025.001.04` **latest** | Addendum Initiation | 1,651 | 0 | 0 | 0 |
| ✅ | `cain.026.001.01` | Addendum Response | 267 | 0 | 1 | 0 |
| ✅ | `cain.026.001.03` | Addendum Response | 396 | 0 | 1 | 0 |
| ✅ | `cain.026.001.04` **latest** | Addendum Response | 466 | 0 | 0 | 0 |
| ✅ | `cain.027.001.01` | Charge Back Initiation | 1,216 | 0 | 1 | 0 |
| ✅ | `cain.027.001.03` | Charge Back Initiation | 1,562 | 0 | 1 | 0 |
| ✅ | `cain.027.001.04` **latest** | Charge Back Initiation | 1,903 | 0 | 0 | 0 |
| ✅ | `cain.028.001.01` | Charge Back Response | 347 | 0 | 1 | 0 |
| ✅ | `cain.028.001.03` | Charge Back Response | 441 | 0 | 1 | 0 |
| ✅ | `cain.028.001.04` **latest** | Charge Back Response | 802 | 0 | 0 | 0 |

[All areas](../MessageCoverage.md)
