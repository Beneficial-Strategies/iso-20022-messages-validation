# catp: Terminal Management

44 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `catp.001.001.01` | ATM Withdrawal Request | 606 | 0 | 0 | 0 |
| ✅ | `catp.001.001.02` | ATM Withdrawal Request | 616 | 0 | 0 | 0 |
| ✅ | `catp.001.001.03` **latest** | ATM Withdrawal Request | 630 | 0 | 0 | 0 |
| ✅ | `catp.002.001.01` | ATM Withdrawal Response | 506 | 0 | 0 | 0 |
| ✅ | `catp.002.001.02` | ATM Withdrawal Response | 504 | 0 | 0 | 0 |
| ✅ | `catp.002.001.03` **latest** | ATM Withdrawal Response | 569 | 0 | 0 | 0 |
| ✅ | `catp.003.001.01` | ATM Withdrawal Completion Advice | 532 | 0 | 0 | 0 |
| ✅ | `catp.003.001.02` | ATM Withdrawal Completion Advice | 539 | 0 | 0 | 0 |
| ✅ | `catp.003.001.03` **latest** | ATM Withdrawal Completion Advice | 564 | 0 | 0 | 0 |
| ✅ | `catp.004.001.01` | ATM Withdrawal Completion Acknowledgement | 222 | 0 | 0 | 0 |
| ✅ | `catp.004.001.02` | ATM Withdrawal Completion Acknowledgement | 223 | 0 | 0 | 0 |
| ✅ | `catp.004.001.03` **latest** | ATM Withdrawal Completion Acknowledgement | 224 | 0 | 0 | 0 |
| ✅ | `catp.005.001.01` | ATM Reject | 50 | 0 | 0 | 0 |
| ✅ | `catp.005.001.02` **latest** | ATM Reject | 50 | 0 | 0 | 0 |
| ✅ | `catp.006.001.01` | ATM Inquiry Request | 570 | 0 | 0 | 0 |
| ✅ | `catp.006.001.02` | ATM Inquiry Request | 579 | 0 | 0 | 0 |
| ✅ | `catp.006.001.03` **latest** | ATM Inquiry Request | 588 | 0 | 0 | 0 |
| ✅ | `catp.007.001.01` | ATM Inquiry Response | 445 | 0 | 0 | 0 |
| ✅ | `catp.007.001.02` | ATM Inquiry Response | 453 | 0 | 0 | 0 |
| ✅ | `catp.007.001.03` **latest** | ATM Inquiry Response | 498 | 0 | 0 | 0 |
| ✅ | `catp.008.001.01` | ATM Completion Advice | 352 | 0 | 0 | 0 |
| ✅ | `catp.008.001.02` | ATM Completion Advice | 361 | 0 | 0 | 0 |
| ✅ | `catp.008.001.03` **latest** | ATM Completion Advice | 369 | 0 | 0 | 0 |
| ✅ | `catp.009.001.01` | ATM Completion Acknowledgement | 223 | 0 | 0 | 0 |
| ✅ | `catp.009.001.02` | ATM Completion Acknowledgement | 224 | 0 | 0 | 0 |
| ✅ | `catp.009.001.03` **latest** | ATM Completion Acknowledgement | 225 | 0 | 0 | 0 |
| ✅ | `catp.010.001.01` | ATMPIN Management Request | 528 | 0 | 0 | 0 |
| ✅ | `catp.010.001.02` | ATMPIN Management Request | 537 | 0 | 0 | 0 |
| ✅ | `catp.010.001.03` **latest** | ATMPIN Management Request | 541 | 0 | 0 | 0 |
| ✅ | `catp.011.001.01` | ATMPIN Management Response | 324 | 0 | 0 | 0 |
| ✅ | `catp.011.001.02` | ATMPIN Management Response | 325 | 0 | 0 | 0 |
| ✅ | `catp.011.001.03` **latest** | ATMPIN Management Response | 327 | 0 | 0 | 0 |
| ✅ | `catp.012.001.01` | ATM Deposit Request | 597 | 0 | 0 | 0 |
| ✅ | `catp.012.001.02` **latest** | ATM Deposit Request | 638 | 0 | 0 | 0 |
| ✅ | `catp.013.001.01` | ATM Deposit Response | 478 | 0 | 0 | 0 |
| ✅ | `catp.013.001.02` **latest** | ATM Deposit Response | 577 | 0 | 0 | 0 |
| ✅ | `catp.014.001.01` | ATM Deposit Completion Advice | 544 | 0 | 0 | 0 |
| ✅ | `catp.014.001.02` **latest** | ATM Deposit Completion Advice | 609 | 0 | 0 | 0 |
| ✅ | `catp.015.001.01` | ATM Deposit Completion Acknowledgement | 226 | 0 | 0 | 0 |
| ✅ | `catp.015.001.02` **latest** | ATM Deposit Completion Acknowledgement | 227 | 0 | 0 | 0 |
| ✅ | `catp.016.001.01` | ATM Transfer Request | 690 | 0 | 0 | 0 |
| ✅ | `catp.016.001.02` **latest** | ATM Transfer Request | 704 | 0 | 0 | 0 |
| ✅ | `catp.017.001.01` | ATM Transfer Response | 582 | 0 | 0 | 0 |
| ✅ | `catp.017.001.02` **latest** | ATM Transfer Response | 650 | 0 | 0 | 0 |

[All areas](../MessageCoverage.md)
