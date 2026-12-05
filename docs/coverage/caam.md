# caam: ATM Management

40 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `caam.001.001.01` | ATM Device Report | 342 | 0 | 0 | 0 |
| ✅ | `caam.001.001.02` | ATM Device Report | 342 | 0 | 0 | 0 |
| ✅ | `caam.001.001.03` | ATM Device Report | 342 | 0 | 0 | 0 |
| ✅ | `caam.001.001.04` | ATM Device Report | 343 | 0 | 0 | 0 |
| ✅ | [`caam.001.001.05`](rules/caam.001.001.05.md) **latest** | ATM Device Report | 343 | 0 | 0 | 0 |
| ✅ | `caam.002.001.01` | ATM Device Control | 286 | 0 | 0 | 0 |
| ✅ | `caam.002.001.02` | ATM Device Control | 286 | 0 | 0 | 0 |
| ✅ | `caam.002.001.03` | ATM Device Control | 286 | 0 | 0 | 0 |
| ✅ | `caam.002.001.04` **latest** | ATM Device Control | 286 | 0 | 0 | 0 |
| ✅ | `caam.003.001.01` | ATM Key Download Request | 471 | 0 | 0 | 0 |
| ✅ | `caam.003.001.02` | ATM Key Download Request | 471 | 0 | 0 | 0 |
| ✅ | `caam.003.001.03` | ATM Key Download Request | 475 | 0 | 0 | 0 |
| ✅ | `caam.003.001.04` | ATM Key Download Request | 475 | 0 | 0 | 0 |
| ✅ | `caam.003.001.05` **latest** | ATM Key Download Request | 479 | 0 | 0 | 0 |
| ✅ | `caam.004.001.01` | ATM Key Download Response | 460 | 0 | 0 | 0 |
| ✅ | `caam.004.001.02` | ATM Key Download Response | 460 | 0 | 0 | 0 |
| ✅ | `caam.004.001.03` | ATM Key Download Response | 464 | 0 | 0 | 0 |
| ✅ | `caam.004.001.04` | ATM Key Download Response | 464 | 0 | 0 | 0 |
| ✅ | `caam.004.001.05` **latest** | ATM Key Download Response | 468 | 0 | 0 | 0 |
| ✅ | `caam.005.001.01` | ATM Diagnostic Request | 169 | 0 | 0 | 0 |
| ✅ | `caam.005.001.02` | ATM Diagnostic Request | 173 | 0 | 0 | 0 |
| ✅ | `caam.005.001.03` **latest** | ATM Diagnostic Request | 174 | 0 | 0 | 0 |
| ✅ | `caam.006.001.01` | ATM Diagnostic Response | 226 | 0 | 0 | 0 |
| ✅ | `caam.006.001.02` **latest** | ATM Diagnostic Response | 226 | 0 | 0 | 0 |
| ✅ | `caam.007.001.01` **latest** | Host To ATM Request | 174 | 0 | 0 | 0 |
| ✅ | `caam.008.001.01` **latest** | Host To ATM Acknowledgement | 169 | 0 | 0 | 0 |
| ✅ | `caam.009.001.01` | ATM Reconciliation Advice | 273 | 0 | 0 | 0 |
| ✅ | `caam.009.001.02` | ATM Reconciliation Advice | 274 | 0 | 0 | 0 |
| ✅ | `caam.009.001.03` **latest** | ATM Reconciliation Advice | 362 | 0 | 0 | 0 |
| ✅ | `caam.010.001.01` | ATM Reconciliation Acknowledgement | 219 | 0 | 0 | 0 |
| ✅ | `caam.010.001.02` | ATM Reconciliation Acknowledgement | 249 | 0 | 0 | 0 |
| ✅ | `caam.010.001.03` **latest** | ATM Reconciliation Acknowledgement | 257 | 0 | 0 | 0 |
| ✅ | `caam.011.001.01` | ATM Exception Advice | 332 | 0 | 0 | 0 |
| ✅ | `caam.011.001.02` **latest** | ATM Exception Advice | 336 | 0 | 0 | 0 |
| ✅ | `caam.012.001.01` | ATM Exception Acknowledgement | 221 | 0 | 0 | 0 |
| ✅ | `caam.012.001.02` **latest** | ATM Exception Acknowledgement | 222 | 0 | 0 | 0 |
| ✅ | `caam.013.001.01` **latest** | ATM Configuration Report | 201 | 0 | 0 | 0 |
| ✅ | `caam.014.001.01` **latest** | ATM Configuration Control | 204 | 0 | 0 | 0 |
| ✅ | `caam.015.001.01` **latest** | ATM Reconciliation Request | 234 | 0 | 0 | 0 |
| ✅ | `caam.016.001.01` **latest** | ATM Reconciliation Response | 234 | 0 | 0 | 0 |

[All areas](../MessageCoverage.md)
