import unittest

import reading_cases as rc


class FakeGraph(rc.Graph):
    def __init__(self):
        self.types = {
            "Root": {"members": [
                {"name": "A", "type": "Text", "min": "0", "max": "1"},
                {"name": "B", "type": "Text", "min": "0", "max": "1"},
                {"name": "Item", "type": "ItemT", "min": "0", "max": "n"},
                {"name": "Pick", "type": "PickChoice", "min": "0", "max": "1"},
            ]},
            "ItemT": {"members": [{"name": "X", "type": "Text", "min": "0", "max": "1"}, {"name": "Amt", "type": "Amount", "min": "0", "max": "1"}]},
            "PickChoice": {"members": [{"name": "Code", "type": "Text", "min": "1", "max": "1"}, {"name": "Other", "type": "Text", "min": "1", "max": "1"}]},
        }


def rule(op, left, right=None, when=None, kind="SimpleRule"):
    must = {"connector": "AND", "rules": [[op, left] + ([right] if right else [])]}
    return {"kind": kind, "must": must, "when": when, "each": None, "eachWhen": None}


class ReferenceReadingTests(unittest.TestCase):
    g = FakeGraph()

    def ok(self, r, tree):
        return rc.evaluate([r], tree, self.g, "Root")

    def test_presence_over_all_items_needs_an_item_and_every_item_to_have_it(self):
        r = rule("Presence", "/Item[*]/X")
        self.assertFalse(self.ok(r, {}))
        self.assertFalse(self.ok(r, {"Item": []}))
        self.assertFalse(self.ok(r, {"Item": [{"X": "$present"}, {"X": "$absent"}]}))
        self.assertTrue(self.ok(r, {"Item": [{"X": "$present"}, {"X": "$present"}]}))

    def test_absence_over_a_collection_is_that_no_item_has_it(self):
        r = rule("Absence", "/Item/X")
        self.assertTrue(self.ok(r, {}))
        self.assertTrue(self.ok(r, {"Item": [{"X": "$absent"}, {}]}))
        self.assertFalse(self.ok(r, {"Item": [{"X": "$absent"}, {"X": "$present"}]}))

    def test_an_absent_value_is_not_equal_to_a_value_and_is_different_from_it(self):
        self.assertFalse(self.ok(rule("EqualToValue", "/A", "true"), {}))
        self.assertTrue(self.ok(rule("DifferentFromValue", "/A", "true"), {}))
        self.assertTrue(self.ok(rule("EqualToValue", "/A", "true"), {"A": "TRUE"}))

    def test_a_condition_makes_the_rule_apply_only_then(self):
        when = {"connector": "AND", "rules": [["Presence", "/A"]]}
        r = rule("Presence", "/B", when=when, kind="ComplexRule")
        self.assertTrue(self.ok(r, {}))
        self.assertFalse(self.ok(r, {"A": "$present"}))
        self.assertTrue(self.ok(r, {"A": "$present", "B": "$present"}))

    def test_the_sum_of_the_items_and_the_number_of_them(self):
        self.assertTrue(self.ok(rule("EqualToValue", "/A", "sum of Item/X"), {"A": "3", "Item": [{"X": "1"}, {"X": "2"}]}))
        self.assertFalse(self.ok(rule("EqualToValue", "/A", "sum of Item/X"), {"A": "2", "Item": [{"X": "1"}, {"X": "2"}]}))
        self.assertTrue(self.ok(rule("EqualToValue", "/A", "number of occurrences of Item"), {"A": "2", "Item": [{}, {}]}))
        self.assertFalse(self.ok(rule("EqualToValue", "/A", "number of occurrences of Item"), {}))

    def test_a_choice_has_only_the_alternative_that_was_chosen(self):
        r = rule("Presence", "/Pick/Code")
        self.assertTrue(self.ok(r, {"Pick": {"Code": "$present"}}))
        self.assertFalse(self.ok(r, {"Pick": {"$none_of": ["Code"]}}))


class CaseMakingTests(unittest.TestCase):
    def test_a_rule_that_is_possible_both_ways_has_cases_of_both(self):
        import random
        g = FakeGraph()
        r = [rule("Presence", "/B", when={"connector": "AND", "rules": [["Presence", "/A"]]}, kind="ComplexRule")]
        trie = rc.atoms(r, g, "Root")
        rng = random.Random(1)
        verdicts = {rc.evaluate(r, rc.gen_node(trie, g, rng), g, "Root") for _ in range(40)}
        self.assertEqual(verdicts, {True, False})

    def test_a_path_the_type_does_not_have_is_skipped(self):
        with self.assertRaises(rc.Skip):
            rc.atoms([rule("Presence", "/Nope")], FakeGraph(), "Root")


if __name__ == "__main__":
    unittest.main()
